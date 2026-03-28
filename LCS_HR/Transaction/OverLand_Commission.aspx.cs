using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Dapper;
using System.Threading.Tasks;

public partial class Transaction_OverLand_Commission : System.Web.UI.Page
{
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


    private int _month;
    private int _year;
    DateTime todate = new DateTime();
    DateTime fromdate = new DateTime();
    DataTable dt_rates = new DataTable();
    string locationID = string.Empty;
    List<string> stationsIDS = new List<string>();
    int startday = Convert.ToInt32(ConfigurationManager.AppSettings["CommissionStartDay"].ToString());
    int endday = Convert.ToInt32(ConfigurationManager.AppSettings["CommissionEndDay"].ToString());
    int monthDiff = Convert.ToInt32(ConfigurationManager.AppSettings["CommissionStartDiff"].ToString());
    DateTime tmpstartdt = new DateTime(); // _year, _month + monthDiff, _dayStart
    DateTime tmpenddt = new DateTime(); // _year, _month, _dayEnd
    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        //if (new List<string> { "124", "133", "129", "122", "010", "127", "031", "135", "125", "144", "110", "105", "118","135" }.Contains(StateHelper.userid))
        //{


        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Overland Commission";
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

        //}
        //else
        //{
        //    Response.Redirect("~/home.aspx", false); Context.ApplicationInstance.CompleteRequest();
        //}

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

        if (ModeUpdate.Value == "0")
        {
            btnUpload.Enabled = true;
        }

    }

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
        //  BindCityCombo();
        getZone();
    }

    protected void btnsave_Click(object sender, EventArgs e)
    {

        _year = int.Parse(ddlYear.SelectedValue);
        _month = int.Parse(ddlMonth.SelectedValue);
        DateTime CreatedDate = DateTime.Now;
        //change here
        tmpstartdt = new DateTime(_year, _month, startday).AddMonths(monthDiff);
        tmpenddt = new DateTime(_year, _month, endday);


        //todate = new DateTime(_year,_month,1); //change here
        todate = tmpstartdt;
        //Code for New Month Order
        //fromdate = new DateTime(_year, _month, DateTime.DaysInMonth(_year, _month)); //change here
        fromdate = tmpenddt;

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

                // Code for NEW MONTH ORDER
                //change here
                //DateTime salarydate = new DateTime(_year,_month,DateTime.DaysInMonth(_year,_month));
                DateTime salarydate = new DateTime(_year, _month, endday);
                DateTime currentdate = DateTime.Now;
                if (!(salarydate <= currentdate))
                {
                    throw new ArgumentException("Process Can not run on current working Month");
                }



                // int resultCredit = 0;
                var rs = con.QueryAsync<string>(@"SELECT DISTINCT `BStationId` FROM lcs_hr.`hr_locationmapping` lm 
WHERE lm.GlLocationId IN(SELECT l.LocationID FROM lcs_setup.locations l
WHERE l.BILLINGCITYID = (SELECT c.station_id FROM lcs_hr.hr_city c WHERE c.Code = @citycode)) AND BStationId IS NOT NULL; ", new { @citycode = dropDownCity.SelectedValue.ToString() }, commandTimeout: int.MaxValue).Result;



                foreach (var item in rs.ToList())
                {
                    stationsIDS.Add(item);
                }


                if (stationsIDS.Count == 0)
                {
                    throw new ArgumentException("Record Not Found");
                }
                // stationid = "00293,01326,00673,01170,00248,01005,01324,00099,00817,00178,01434,00306,00697,00839,01017,01067,01325,01307";
                string chkQuery = @"SELECT * FROM `hr_olecommission` WHERE COMYEAR = " + _year + " AND COMMONTH = " + _month + " AND StationId IN (" + string.Join(",", stationsIDS) + ");";
                DataTable dt_comm = DAL.ExecuteDataTable(con, CommandType.Text, chkQuery);
                if (dt_comm.Rows.Count > 0)
                {
                    throw new ArgumentException("Commission Already Processed.");
                }

                if (stationsIDS.Count == 0)
                {
                    throw new ArgumentException("Station ID is not define for the selected city");
                }


                var loc = con.QueryAsync<string>(@"SELECT DISTINCT `GlLocationId` FROM lcs_hr.`hr_locationmapping` WHERE
                  BStationId IN @STN; ", new { @STN = stationsIDS }, commandTimeout: int.MaxValue).Result;

                foreach (var item in loc.ToList())
                {
                    locationID += item.ToString() + ",";
                }
                if (string.IsNullOrEmpty(locationID))
                {
                    throw new ArgumentException("Location ID is not define for the selected city");
                }
                else
                {
                    locationID = locationID.TrimEnd(',');
                }

                // locationID = "9281";
                dt_rates = DAL.ExecuteDataTable(con, CommandType.Text, "SELECT RateID,`Type`,`RateType`,Rate,IsPercent FROM hr_commissionpolicy ;");

                if (dt_rates == null || dt_rates.Rows.Count == 0)
                {
                    throw new ArgumentException("Commission Rates not defined.");
                }


                GetOleCommissionDataFromMIS().Wait();

                GetRBICreditCommissionDataFromMIS().Wait();

                CalculateCommissionOPS_Staff().Wait();
                CalculateCommissionOLE_Leopards().Wait();
                CalculateCommissionExpressBookingCreditINTL().Wait();


                CalculateCommissionRBICredit().Wait();

                // No need for this Method Project
                //CalculateCommissionExpressBookingCreditProject().Wait();
                CalculateCommissionDeliveryCredit().Wait();


                bool chkBS = chkBillingStatus.Checked ? true : false;
                bool chkAtt = chkAttendanceStatus.Checked ? true : false;

                string confirmationQuery = @"INSERT INTO `hr_acknowledgment` VALUES(2," + StateHelper.userid + ",Now()," + chkBS + "," + chkAtt + ",NULL,NULL)";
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

    private void ValidatePage(MySqlConnection con)
    {
        if (LCS.IsProcessesClosed(con, _year, _month, dropDownCity.SelectedValue.Trim()))
        {
            throw new ArgumentException("You cannot run Commission Process for the selected month. All processes for selected month have been locked!");
        }
    }

    private async Task<bool> GetOleCommissionDataFromMIS()
    {
        try
        {
            var _con = new MySqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["MIS"].ConnectionString);
            await _con.OpenAsync();

            string query = @"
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
AND a.billing_date BETWEEN @toDate AND @fromDate AND a.`Station_id` IN @cityID
AND a.amount !=0 AND a.cour_id<>'00000' AND a.is_deleted=0

GROUP BY 
a.Station_id,
a.cour_id

UNION 

SELECT
x.Station_id,
'' AS cour_id,
'' AS cour_name,
-- c.CITY_NAME AS HUB_Name,
COUNT(DISTINCT(x.cn_number)) AS No_Of_Shipment,
SUM(x.NUMBER_PIECES) AS No_of_Pieces ,
SUM(x.Weight) AS Total_Weight,
x.RateID

FROM (
SELECT 
d.Station_id, d.cn_number 
,MAX(d.NUMBER_PIECES) AS NUMBER_PIECES
,MAX(t.weight/1000) AS Weight
, CASE WHEN d.Station_id=d.ORIGON_CITY_ID THEN 2 ELSE 3 END AS RateID
FROM (
SELECT
d.Station_id,
d.cn_number,
b.weight weight,
MAX(CONCAT (d.BOOK_DATE,'',d.BOOK_TIME))MaxTime
FROM lcs_db.book_dispatch d
INNER JOIN lcs_billing_download.billing_details b ON d.CN_NUMBER=b.cn_number AND b.is_deleted=0
INNER JOIN lcs_billing_download.shipment_codes s ON b.shipment_type_id=s.shipment_code_id

WHERE 
1=1
AND b.shipment_type_id IN (3,8)
AND d.STATUS_CODE IN ('DP','FW')
AND d.`BOOK_DATE` BETWEEN @toDate AND @fromDate
 AND d.Station_id IN @cityID
GROUP BY d.Station_id,d.cn_number) t
INNER JOIN lcs_db.book_dispatch d ON d.CN_NUMBER=t.CN_NUMBER AND CONCAT (d.BOOK_DATE,'',d.BOOK_TIME)=t.MaxTime  


WHERE 
1=1
AND d.STATUS_CODE IN ('DP','FW')
AND d.Station_id NOT IN (IF (@hrcity='001', '00592',IF(@hrcity='002','00789',0)))

GROUP BY d.Station_id, d.cn_number ) AS X
INNER JOIN lcs.city c ON x.Station_id=c.CITY_ID
GROUP BY x.Station_id,RateID




/*SELECT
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
AND d.`BOOK_DATE` BETWEEN @toDate AND @fromDate AND d.Station_id IN @cityID
AND d.Station_id NOT IN (IF (@hrcity='001', '00592',IF(@hrcity='002','00789',0)))
GROUP BY 
d.Station_id,RateID*/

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
INNER JOIN lcs_billing_download.billing_details b ON ar.CN_NUMBER=b.cn_number AND b.is_deleted=0
INNER JOIN lcs_billing_download.shipment_codes s ON b.shipment_type_id=s.shipment_code_id

WHERE b.shipment_type_id IN (3,8)
AND ar.STATUS='DV'
AND ar.DELIVERY_DATE BETWEEN @toDate AND @fromDate AND ar.ARVL_DEST IN @cityID 
GROUP BY 
ar.ARVL_DEST,RateID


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
AND a.billing_date BETWEEN @toDate AND @fromDate AND a.`Station_id` IN @cityID
AND a.amount !=0 AND a.cour_id<>'00000' AND a.is_deleted=0 GROUP BY a.cour_id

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
AND a.billing_date BETWEEN @toDate AND @fromDate  AND a.`Station_id` IN @cityID 
AND a.amount !=0 AND a.cour_id<>'00000' AND a.is_deleted=0 GROUP BY a.cour_id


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

AND a.billing_date BETWEEN @toDate AND @fromDate  AND a.`Station_id` IN @cityID 
AND a.amount !=0 AND a.cour_id<>'00000' AND a.is_deleted=0 GROUP BY a.cour_id;

";

            List<OLECommissionList> objOleComm = (List<OLECommissionList>)(await _con.QueryAsync<OLECommissionList>(query, new { @fromDate = fromdate.ToString("yyyy-MM-dd"), @toDate = todate.ToString("yyyy-MM-dd"), @cityID = stationsIDS, @hrcity = dropDownCity.SelectedValue.ToString() }, commandTimeout: int.MaxValue));



            query = $@"WITH a AS (SELECT cn_number,Arvl_Origin,STATUS,delivery_date,ACTIVITY_DATE,ACTIVITY_TIME,COURIER_ID,Cour_Name,pcs,WEIGHT,ARVL_DEST 
FROM lcs_db.arival  WHERE COUR_DATE BETWEEN @fromdate AND @todate 
AND STATUS IN ('DV','DS','DR','DW')
AND ARVL_DEST IN @stations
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
g.amount AS `BillingAmount`,g.`Station_id` AS `BillingOrigin`,g.`dest_City_id` AS `BillingDestination`,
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


            var rs = await _con.QueryAsync<DeliveryCommission>(query, new { @fromdate = todate.ToString("yyyy-MM-dd"), @todate = fromdate.ToString("yyyy-MM-dd"), @stations = stationsIDS }, commandTimeout: int.MaxValue);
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

    //    private async Task<bool> GetRBICreditCommissionDataFromMIS()
    //    {

    //        try
    //        {


    //            var _con = new MySqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["MIS"].ConnectionString);
    //            var conn = new MySqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["connectionstring"].ConnectionString);
    //            //  List<string> clients = conn.QueryAsync<string>(@"SELECT r.ClientId FROM rbi_clients r WHERE r.Station_id='ALL' OR  r.Station_id   IN @STN; ", new { @STN = stationsIDS }, commandTimeout: int.MaxValue).Result.ToList();


    //            await _con.OpenAsync();

    //            string query = @"
    //                        SELECT xbb.*, 
    //                               IF(OldIncentive > NewIncentive, OldIncentive, NewIncentive) AS FinalIncentive 
    //                        FROM (
    //                            SELECT xb.*, 
    //                                   (CASE 
    //                                       WHEN ShipmentType = 'Local' AND RateID IN (75, 76, 77, 78) THEN 
    //                                           (CASE 
    //                                               WHEN xb.client_id = (SELECT Client_ID 
    //                                                                    FROM lcs_billing_download.rbi_clients r 
    //                                                                    WHERE r.Client_ID = xb.client_id AND r.Station_Id = xb.Station_ID) 
    //                                               THEN (SELECT Local_Rate 
    //                                                     FROM lcs_billing_download.rbi_clients r 
    //                                                     WHERE r.Client_ID = xb.client_id AND r.Station_Id = xb.Station_ID) 
    //                                               ELSE 1 
    //                                           END)  
    //                                       WHEN ShipmentType = 'Domestic' AND RateID IN (75, 76, 77, 78) THEN  
    //                                           (CASE 
    //                                               WHEN xb.client_id = (SELECT Client_ID 
    //                                                                    FROM lcs_billing_download.rbi_clients r 
    //                                                                    WHERE r.Client_ID = xb.client_id AND r.Station_Id = xb.Station_ID) 
    //                                               THEN (SELECT Domestic_Rate 
    //                                                     FROM lcs_billing_download.rbi_clients r 
    //                                                     WHERE r.Client_ID = xb.client_id AND r.Station_Id = xb.Station_ID) 
    //                                               ELSE 2 
    //                                           END) 
    //                                       WHEN RateID = 78 THEN xb.Total_Weight * 0.20 
    //                                       ELSE 0 
    //                                   END) AS OldIncentive, 
    //                                   (CASE 
    //                                       WHEN RateID = 75 THEN 
    //                                           (CASE 
    //                                               WHEN xb.client_id = (SELECT Client_ID 
    //                                                                    FROM lcs_billing_download.rbi_clients r 
    //                                                                    WHERE r.Client_ID = xb.client_id AND r.Station_Id = xb.Station_ID) 
    //                                               THEN 0 
    //                                               ELSE 
    //                                                   (CASE 
    //                                                       WHEN epd.appoint_date <= '2023-07-01 00:00:00' THEN (xb.Total_Amount * 5.5 / 100)
    //                                                       ELSE (xb.Total_Amount * 10.0 / 100)
    //                                                   END) 
    //                                           END) 
    //                                       WHEN RateID = 76 THEN 
    //                                           (CASE 
    //                                               WHEN xb.client_id = (SELECT Client_ID 
    //                                                                    FROM lcs_billing_download.rbi_clients r 
    //                                                                    WHERE r.Client_ID = xb.client_id AND r.Station_Id = xb.Station_ID) 
    //                                               THEN 0 
    //                                               ELSE 
    //                                                   (CASE 
    //                                                       WHEN epd.appoint_date <= '2023-07-01 00:00:00' THEN (xb.Total_Amount * 1.75 / 100)
    //                                                       ELSE (xb.Total_Amount * 2.5 / 100)
    //                                                   END) 
    //                                           END) 
    //                                       WHEN RateID = 77 THEN 
    //                                           (CASE 
    //                                               WHEN xb.client_id = (SELECT Client_ID 
    //                                                                    FROM lcs_billing_download.rbi_clients r 
    //                                                                    WHERE r.Client_ID = xb.client_id AND r.Station_Id = xb.Station_ID) 
    //                                               THEN 0 
    //                                               ELSE 
    //                                                   (CASE 
    //                                                       WHEN epd.appoint_date <= '2023-07-01 00:00:00' THEN (xb.Total_Amount * 1.5 / 100)
    //                                                       ELSE (xb.Total_Amount * 2.0 / 100)
    //                                                   END) 
    //                                           END)  
    //                                       WHEN RateID = 78 THEN 
    //                                           (CASE 
    //                                               WHEN xb.client_id = (SELECT Client_ID 
    //                                                                    FROM lcs_billing_download.rbi_clients r 
    //                                                                    WHERE r.Client_ID = xb.client_id AND r.Station_Id = xb.Station_ID) 
    //                                               THEN 0 
    //                                               ELSE 
    //                                                   (CASE 
    //                                                       WHEN epd.appoint_date <= '2023-07-01 00:00:00' THEN (xb.Total_Amount * 1.75 / 100)
    //                                                       ELSE (xb.Total_Amount * 2.0 / 100)
    //                                                   END) 
    //                                           END) 
    //                                       ELSE 0 
    //                                   END) AS NewIncentive 
    //                            FROM (
    //                                SELECT a.Station_id, 
    //                                       a.cour_id, 
    //                                       a.cour_name, 
    //                                       IF(a.Station_Id = a.dest_City_id, 'Local', 'Domestic') AS ShipmentType, 
    //                                       IF(a.weight / 1000 <= 2, 'UpTo2Kg', 'Above2Kg') AS WeightSlab, 
    //                                       a.cn_number, 
    //                                       a.shipment_type_id, 
    //                                       a.client_id, 
    //                                       a.amount AS Total_Amount, 
    //                                       a.weight / 1000 AS Total_Weight, 
    //                                       (CASE 
    //                                           WHEN (a.shipment_type_id IN (1, 9, 10) AND (a.weight / 1000) <= 2) THEN 75 
    //                                           WHEN (a.shipment_type_id IN (1, 9, 10) AND (a.weight / 1000) > 2) THEN 76 
    //                                           WHEN a.shipment_type_id IN (2) THEN 77 
    //                                           WHEN a.shipment_type_id IN (3, 8) THEN 78 
    //                                           ELSE 0 
    //                                       END) AS RateID 
    //                                FROM lcs_billing_download.billing_details a  
    //                                WHERE a.shipment_type_id IN (1, 9, 10, 2, 3, 8) 
    //                                  AND a.Billing_Type = 'CREDIT' 
    //                                  AND a.billing_date BETWEEN @toDate AND @fromDate  
    //                                  AND a.Station_id IN @cityID 
    //                                  AND a.amount != 0 
    //                                  AND a.cour_id <> '00000' 
    //                                  AND a.is_deleted = 0  
    //                                GROUP BY a.cn_number, 
    //                                         a.Station_id, 
    //                                         a.cour_id, 
    //                                         RateID 
    //                                ORDER BY RateID
    //                            ) AS xb 
    //                            JOIN lcs_hr.hr_employeepersonaldetail epd 
    //                            ON xb.cour_id = epd.emp_id
    //                        ) AS xbb;
    //            ";

    //            // old query
    ////            var query = @"SELECT xbb.*,IF(OldIncentive>NewIncentive,OldIncentive,NewIncentive) AS FinalIncentive FROM (
    ////SELECT xb.*,
    ////(
    ////CASE WHEN ShipmentType = 'Local' AND RateID IN (75,76,77) THEN 

    ////(CASE WHEN xb.client_id = (SELECT Client_ID FROM lcs_billing_download.rbi_clients r WHERE r.Client_ID =xb.client_id AND r.Station_Id = xb.Station_ID ) 
    ////THEN (SELECT Local_Rate FROM lcs_billing_download.rbi_clients r WHERE r.Client_ID =xb.client_id AND r.Station_Id = xb.Station_ID) ELSE 1 END )  


    ////WHEN ShipmentType = 'Domestic' AND RateID IN (75,76,77) THEN  

    ////(CASE WHEN xb.client_id = (SELECT Client_ID FROM lcs_billing_download.rbi_clients r WHERE r.Client_ID =xb.client_id AND r.Station_Id = xb.Station_ID ) 
    ////THEN (SELECT Domestic_Rate FROM lcs_billing_download.rbi_clients r WHERE r.Client_ID =xb.client_id AND r.Station_Id = xb.Station_ID) ELSE 2 END ) 

    ////WHEN RateID = 78 THEN xb.Total_Weight * 0.20 ELSE 0 END
    ////) AS OldIncentive,

    ////-- if(ShipmentType = 'Local' , xb.No_of_Pieces * 1 , xb.No_of_Pieces * 2 ) As OldIncentive,
    ////(CASE WHEN RateID = 75 THEN 

    ////(CASE WHEN xb.client_id = (SELECT Client_ID FROM lcs_billing_download.rbi_clients r WHERE r.Client_ID =xb.client_id AND r.Station_Id = xb.Station_ID ) 
    ////THEN 0 ELSE (xb.Total_Amount * 8/100) END ) 

    ////WHEN RateID = 76 THEN 
    ////(CASE WHEN xb.client_id = (SELECT Client_ID FROM lcs_billing_download.rbi_clients r WHERE r.Client_ID =xb.client_id AND r.Station_Id = xb.Station_ID ) 
    ////THEN 0 ELSE (xb.Total_Amount * 2.5/100) END ) 


    ////WHEN RateID = 77 THEN
    ////(CASE WHEN xb.client_id = (SELECT Client_ID FROM lcs_billing_download.rbi_clients r WHERE r.Client_ID =xb.client_id AND r.Station_Id = xb.Station_ID ) 
    ////THEN 0 ELSE (xb.Total_Amount * 2/100) END )  


    ////WHEN RateID = 78 THEN 
    ////(CASE WHEN xb.client_id = (SELECT Client_ID FROM lcs_billing_download.rbi_clients r WHERE r.Client_ID =xb.client_id AND r.Station_Id = xb.Station_ID ) 
    ////THEN 0 ELSE (xb.Total_Amount * 2/100) END ) 
    ////ELSE 0 END)
    //// AS NewIncentive

    //// FROM (
    ////SELECT 
    ////a.Station_id,
    ////a.cour_id,
    ////a.cour_name,
    ////IF(a.Station_Id = a.dest_City_id , 'Local','Domestic') AS ShipmentType,
    ////IF(a.weight/1000 <= 2 , 'UpTo2Kg','Above2Kg') AS WeightSlab,
    ////a.cn_number  ,
    ////a.shipment_type_id,
    ////a.client_id,
    ////a.amount AS Total_Amount ,
    ////a.weight/1000 AS Total_Weight,


    ////(CASE WHEN (a.shipment_type_id IN (1,9,10) AND (a.weight/1000) <= 2 ) THEN 75
    ////WHEN (a.shipment_type_id IN (1,9,10) AND (a.weight/1000) > 2 ) THEN 76
    ////WHEN a.shipment_type_id IN (2)   THEN 77
    ////WHEN a.shipment_type_id IN (3,8)   THEN 78
    ////ELSE 0 END)
    //// AS RateID

    ////FROM lcs_billing_download.billing_details a  
    ////WHERE a.shipment_type_id IN (1,9,10,2,3,8) _
    ////-- AND a.client_id NOT IN ()
    ////AND a.Billing_Type='CREDIT'
    ////AND a.billing_date BETWEEN  @toDate AND @fromDate  AND a.`Station_id` IN @cityID 
    ////AND a.amount !=0 AND a.cour_id<>'00000' AND a.is_deleted=0  
    ////-- AND a.cour_id = '29093'

    ////GROUP BY 
    ////a.cn_number,
    ////a.Station_id,
    ////a.cour_id,
    ////RateID

    ////ORDER BY RateID) AS xb ) AS xbb;"

    //            List<Rbi_Incentive_Detail> objRbiIncetive = (List<Rbi_Incentive_Detail>)(await _con.QueryAsync<Rbi_Incentive_Detail>(query, new { @fromDate = fromdate.ToString("yyyy-MM-dd"), @toDate = todate.ToString("yyyy-MM-dd"), @cityID = stationsIDS /*, @clnts = clients */}, commandTimeout: 12000));

    //            await SaveRBICommission(objRbiIncetive);
    //            return true;
    //        }

    //        catch (Exception ex)
    //        {
    //            throw ex;
    //        }
    //    }

    private async Task<bool> GetRBICreditCommissionDataFromMIS()
    {
        try
        {
            var misConnectionString = System.Configuration.ConfigurationManager.ConnectionStrings["MIS"].ConnectionString;
            var con = System.Configuration.ConfigurationManager.ConnectionStrings["connectionstring"].ConnectionString;

            // Fetch employee data from the local server
            // var employeeTable = await GetEmployeeDataAsync(con);

            using (var _con = new MySqlConnection(misConnectionString))
            {
                await _con.OpenAsync();


                //Comment by hammad for testing

                //                string query = @"WITH incentives AS (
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
                //		AND a.billing_date BETWEEN @toDate AND @fromDate 
                //		AND a.Station_id IN @cityID
                //		AND a.amount != 0 
                //		AND a.cour_id <> '00000' 
                //		AND a.is_deleted = 0  
                //    ) sub
                //)
                //SELECT *,
                //       IF(OldIncentive > NewIncentive, OldIncentive, NewIncentive) AS FinalIncentive
                //FROM incentives;
                //";


                string query = @"WITH incentives AS (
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
                		AND a.billing_date BETWEEN @toDate AND @fromDate 
                		AND a.Station_id IN @cityID
                		AND a.amount != 0 
                		AND a.cour_id <> '00000' 
                		AND a.is_deleted = 0  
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


                // Execute the query and fetch results
                List<Rbi_Incentive_Detail> objRbiIncetive = (List<Rbi_Incentive_Detail>)(await _con.QueryAsync<Rbi_Incentive_Detail>(query, new
                {
                    @fromDate = fromdate.ToString("yyyy-MM-dd"),
                    @toDate = todate.ToString("yyyy-MM-dd"),
                    @cityID = stationsIDS
                }, commandTimeout: 12000));

                // Save the results (assuming you have a method SaveRBICommission for this)
                await SaveRBICommission(objRbiIncetive);
                return true;
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    //private async Task<DataTable> GetEmployeeDataAsync(string connectionString)
    //{
    //    using (var conn = new MySqlConnection(connectionString))
    //    {
    //        await conn.OpenAsync();

    //        var queryForEmployee = "SELECT emp_no, appoint_date FROM lcs_hr.hr_employeepersonaldetail";
    //        var employeeDetails = (await conn.QueryAsync<EmployeeDetailsList>(queryForEmployee)).ToList();

    //        // Create a DataTable for passing as a parameter
    //        var employeeTable = new DataTable();
    //        employeeTable.Columns.Add("emp_no", typeof(int));
    //        employeeTable.Columns.Add("appoint_date", typeof(DateTime));

    //        foreach (var employee in employeeDetails)
    //        {
    //            employeeTable.Rows.Add(employee.emp_no, employee.appoint_date);
    //        }

    //        return employeeTable;
    //    }
    //}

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

    public async Task<bool> SaveOLECommission(List<OLECommissionList> objOleComm)
    {
        var con = new MySqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["connectionstring"].ConnectionString);
        await con.OpenAsync();
        var trans = await con.BeginTransactionAsync();

        await con.ExecuteAsync(" DELETE FROM `hr_olecommission` WHERE `ComYear` = " + _year + " AND `ComMonth` =" + _month + " AND  `StationId` IN (" + string.Join(",", stationsIDS) + ");", transaction: trans);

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

            }), transaction: trans, commandTimeout: int.MaxValue);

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
    //    await con.ExecuteAsync(" DELETE FROM `hr_RBI_Incentive_Detail` WHERE `year` = " + _year + " AND `month` =" + _month + " AND  `Station_id` IN (" + string.Join(",", stationsIDS) + ");", commandTimeout: int.MaxValue, transaction: Deltrans);
    //    Deltrans.Commit();
    //    MySqlTransaction Inserttrans = null;
    //    await con.CloseAsync();

    //    try
    //    {
    //        List<Rbi_Incentive_Detail_Chuncked> chunkedData = new List<Rbi_Incentive_Detail_Chuncked>();
    //        int counter = 0;
    //        Inserttrans = null;
    //        //await con.OpenAsync();
    //        await con.OpenAsync();
    //        Inserttrans = await con.BeginTransactionAsync();
    //        string query = string.Empty;
    //        foreach (var dt in objRBIComm)
    //        {
    //            chunkedData.Add(new Rbi_Incentive_Detail_Chuncked
    //            {
    //                Station_Id = dt.Station_Id,
    //                Cour_Id = dt.Cour_Id,
    //                cour_name = dt.cour_name,
    //                ShipmentType = dt.ShipmentType,
    //                WeightSlab = dt.WeightSlab,
    //                cn_number = dt.cn_number,
    //                shipment_type_id = dt.shipment_type_id,
    //                client_id = dt.client_id,
    //                Total_Amount = dt.Total_Amount,
    //                Total_Weight = dt.Total_Weight,
    //                RateID = dt.RateID,
    //                OldIncentive = dt.OldIncentive,
    //                NewIncentive = dt.NewIncentive,
    //                FinalIncentive = dt.FinalIncentive,
    //                CreatedBy = StateHelper.userid,
    //                CreatedDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
    //                Year = _year,
    //                Month = _month
    //            });

    //            counter++;
    //            if (counter == 10000)
    //            {
    //                query = string.Format(@"
    //                INSERT INTO `lcs_hr`.`hr_RBI_Incentive_Detail` VALUES( @stationId,@courierId,@courierName,@ShipmentType,@WeightSlab, @CnNumber,@ShimentTypeID,@Client_ID,@TotalAmt, @TotalWeight, @RateID, @OldIncentive,@NewIncentive ,@FinalIncentive,@createBy,@CreateDate,@year,@month)"
    //                );
    //                await con.ExecuteAsync(query, chunkedData.Select(x => new
    //                {
    //                    @stationId = x.Station_Id,
    //                    @courierId = x.Cour_Id,
    //                    @courierName = x.cour_name,
    //                    @ShipmentType = x.ShipmentType,
    //                    @WeightSlab = x.WeightSlab,
    //                    @CnNumber = x.cn_number,
    //                    @ShimentTypeID = x.shipment_type_id,
    //                    @Client_ID = x.client_id,
    //                    @TotalAmt = x.Total_Amount,
    //                    @TotalWeight = x.Total_Weight,
    //                    @RateID = x.RateID,
    //                    @OldIncentive = x.OldIncentive,
    //                    @NewIncentive = x.NewIncentive,
    //                    @FinalIncentive = x.FinalIncentive,
    //                    @createBy = StateHelper.userid,
    //                    @CreateDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
    //                    @year = _year,
    //                    @month = _month
    //                }), transaction: Inserttrans, commandTimeout: int.MaxValue);
    //                counter = 0;
    //                chunkedData.Clear();
    //                Inserttrans.Commit();
    //            }
    //            //}),commandTimeout: int.MaxValue, transaction: Inserttrans);
    //        }



    //        await con.CloseAsync();
    //        return true;

    //    }
    //    catch (Exception ex)
    //    {
    //        await con.OpenAsync();
    //        Inserttrans.Rollback();
    //        con.CloseAsync().Wait();
    //        throw ex;
    //    }

    //    //return  true;
    //}



    public async Task<bool> SaveRBICommission(List<Rbi_Incentive_Detail> objRBIComm)
    {
        var conStr = System.Configuration.ConfigurationManager.ConnectionStrings["connectionstring"].ConnectionString;
        var batchSize = 1000; // Define batch size
        var maxParallelTasks = 5; // Max number of parallel tasks to run simultaneously

        try
        {
            using (var con = new MySqlConnection(conStr))
            {
                await con.OpenAsync();

                // Delete existing data in a single transaction
                using (var Deltrans = await con.BeginTransactionAsync())
                {
                    await con.ExecuteAsync(
                        "DELETE FROM lcs_hr.hr_RBI_Incentive_Detail WHERE year = @Year AND month = @Month AND Station_id IN @StationIDs;",
                        new { Year = _year, Month = _month, StationIDs = stationsIDS },
                        transaction: Deltrans, commandTimeout: int.MaxValue);
                    Deltrans.Commit();
                }

                // Split data into batches
                var batches = objRBIComm.Select((item, index) => new { item, index })
                                        .GroupBy(x => x.index / batchSize)
                                        .Select(g => g.Select(x => x.item).ToList())
                                        .ToList();

                // Process batches in parallel
                var tasks = new List<Task>();

                foreach (var batch in batches)
                {
                    // Limit the degree of parallelism to avoid overwhelming the server
                    if (tasks.Count >= maxParallelTasks)
                    {
                        await Task.WhenAny(tasks);
                        tasks = tasks.Where(t => !t.IsCompleted).ToList();
                    }

                    tasks.Add(InsertBatchAsync(batch, conStr));
                }

                await Task.WhenAll(tasks); // Wait for all tasks to complete
            }

            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
            throw;
        }
    }

    private async Task InsertBatchAsync(List<Rbi_Incentive_Detail> batch, string connectionString)
    {
        DateTime parsedDate;
        using (var con = new MySqlConnection(connectionString))
        {
            await con.OpenAsync();
            using (var transaction = await con.BeginTransactionAsync())
            {

                try
                {
                    string query = @"
                INSERT INTO lcs_hr.hr_RBI_Incentive_Detail
                (Station_Id, Cour_Id, cour_name, ShimpmentType, WeightSlab, cn_number, ShipmentTypeID, client_id, 
                ClientName, ClientStatus, RBIExclude, ShipmentCategory, Total_Amount, Total_Weight, RateID, OldRateID,
                ClientAcntOpen, CodeType, RbiClinetID, Emp_No, OldIncentive, NewIncentive, FinalIncentive, Create_By, Created_Date, Year, Month)
                VALUES
                (@stationId, @courierId, @courierName, @ShimpmentType, @WeightSlab, @CnNumber, @ShipmentTypeID, @Client_ID,
                @ClientName, @ClientStatus, @RBIExclude, @ShipmentCategory,@TotalAmt, @TotalWeight, @RateID, @OldRateID,
                @ClientAcntOpen, @CodeType, @RbiClinetID, @Emp_No, @OldIncentive, @NewIncentive, @FinalIncentive, 
                @CreateBy, @CreateDate, @year, @month);";

                    var chunkedData = batch.Select(x => new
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
                        ClientAcntOpen = DateTime.TryParse(x.ClientAcntOpen, out parsedDate)
                            ? parsedDate.ToString("yyyy-MM-dd HH:mm:ss")
                            : x.ClientAcntOpen,
                        CodeType = x.CodeType,
                        RbiClinetID = x.RBIClinetID,
                        Emp_No = x.Emp_No,
                        OldIncentive = x.OldIncentive,
                        NewIncentive = x.NewIncentive,
                        FinalIncentive = x.FinalIncentive,
                        CreateBy = StateHelper.userid,
                        CreateDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                        year = _year,
                        month = _month
                    });

                    await con.ExecuteAsync(query, chunkedData, transaction: transaction, commandTimeout: int.MaxValue);

                    transaction.Commit();
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }
    }


    //public async Task<bool> SaveRBICommission(List<Rbi_Incentive_Detail> objRBIComm)
    //{
    //    var con = new MySqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["connectionstring"].ConnectionString);

    //    // Only Open When Karachi Data is too long 
    //    //var con = new MySqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["MIS"].ConnectionString);

    //    await con.OpenAsync();



    //    var Deltrans = await con.BeginTransactionAsync();
    //    await con.ExecuteAsync(" DELETE FROM lcs_hr.hr_RBI_Incentive_Detail WHERE year = " + _year + " AND month =" + _month + " AND  Station_id IN (" + string.Join(",", stationsIDS) + ");", commandTimeout: int.MaxValue, transaction: Deltrans);
    //    Deltrans.Commit();

    //    // Insertion part
    //    MySqlTransaction Inserttrans = null;
    //    await con.CloseAsync();

    //    try
    //    {
    //        List<Rbi_Incentive_Detail_Chuncked> chunkedData = new List<Rbi_Incentive_Detail_Chuncked>();
    //        int counter = 0;
    //        DateTime parsedDate;
    //        await con.OpenAsync();
    //        Inserttrans = await con.BeginTransactionAsync();

    //        foreach (var dt in objRBIComm)
    //        {
    //            chunkedData.Add(new Rbi_Incentive_Detail_Chuncked
    //            {
    //                Station_Id = dt.Station_Id,
    //                Cour_Id = dt.Cour_Id,
    //                cour_name = dt.cour_name,
    //                ShipmentType = dt.ShipmentType,
    //                WeightSlab = dt.WeightSlab,
    //                cn_number = dt.cn_number,
    //                shipment_type_id = dt.shipment_type_id,
    //                client_id = dt.client_id,
    //                ClientName = dt.ClientName,
    //                ClientStatus = dt.ClientStatus,
    //                RBIExclude = dt.RBIExclude,
    //                ShipmentCategory = dt.ShipmentCategory,
    //                Total_Amount = dt.Total_Amount,
    //                Total_Weight = dt.Total_Weight,
    //                RateID = dt.RateID,
    //                OldRateID = dt.OldRateID,
    //                ClientAcntOpen = DateTime.TryParse(dt.ClientAcntOpen, out parsedDate)
    //                    ? parsedDate.ToString("yyyy-MM-dd HH:mm:ss")
    //                    : dt.ClientAcntOpen,
    //                CodeType = dt.CodeType,
    //                RBIClinetID = dt.RBIClinetID,
    //                Emp_No = dt.Emp_No,
    //                OldIncentive = dt.OldIncentive,
    //                NewIncentive = dt.NewIncentive,
    //                FinalIncentive = dt.FinalIncentive,
    //                CreatedBy = StateHelper.userid,
    //                CreatedDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
    //                Year = _year,
    //                Month = _month
    //            });

    //            counter++;
    //            if (counter == 1000)
    //            {
    //                string query = @"
    //                INSERT INTO lcs_hr.hr_RBI_Incentive_Detail
    //                (Station_Id, Cour_Id, cour_name, ShimpmentType, WeightSlab, cn_number, ShipmentTypeID, client_id,
    //                ClientName, ClientStatus, RBIExclude, ShipmentCategory,Total_Amount, Total_Weight, RateID, OldRateID,
    //                ClientAcntOpen, CodeType, RbiClinetID, Emp_No, OldIncentive, NewIncentive, FinalIncentive, Create_By, Created_Date, Year, Month)
    //                VALUES
    //                (@stationId, @courierId, @courierName, @ShimpmentType, @WeightSlab, @CnNumber, @ShipmentTypeID,@Client_ID, 
    //                @ClientName, @ClientStatus, @RBIExclude, @ShipmentCategory, @TotalAmt, @TotalWeight, @RateID, @OldRateID,
    //                @ClientAcntOpen, @CodeType, @RbiClinetID, @Emp_No, @OldIncentive, @NewIncentive, @FinalIncentive,
    //                @CreateBy, @CreatedDate, @year, @month);";

    //                await con.ExecuteAsync(query, chunkedData.Select(x => new
    //                {
    //                    stationId = x.Station_Id,
    //                    courierId = x.Cour_Id,
    //                    courierName = x.cour_name,
    //                    ShimpmentType = x.ShipmentType,
    //                    WeightSlab = x.WeightSlab,
    //                    CnNumber = x.cn_number,
    //                    ShipmentTypeID = x.shipment_type_id,
    //                    Client_ID = x.client_id,
    //                    ClientName = x.ClientName,
    //                    ClientStatus = x.ClientStatus,
    //                    RBIExclude = x.RBIExclude,
    //                    ShipmentCategory = x.ShipmentCategory,
    //                    TotalAmt = x.Total_Amount,
    //                    TotalWeight = x.Total_Weight,
    //                    RateID = x.RateID,
    //                    OldRateID = x.OldRateID,
    //                    ClientAcntOpen = x.ClientAcntOpen,
    //                    CodeType = x.CodeType,
    //                    RbiClinetID = x.RBIClinetID,
    //                    Emp_No = x.Emp_No,
    //                    OldIncentive = x.OldIncentive,
    //                    NewIncentive = x.NewIncentive,
    //                    FinalIncentive = x.FinalIncentive,
    //                    CreateBy = StateHelper.userid,
    //                    CreatedDate = x.CreatedDate,
    //                    year = x.Year,
    //                    month = x.Month
    //                }), transaction: Inserttrans, commandTimeout: int.MaxValue);

    //                counter = 0;
    //                chunkedData.Clear();
    //                Inserttrans.Commit();
    //                Inserttrans = await con.BeginTransactionAsync();
    //            }
    //        }

    //        // Insert remaining data
    //        if (counter > 0)
    //        {
    //            string query = @"
    //            INSERT INTO lcs_hr.hr_RBI_Incentive_Detail
    //            (Station_Id, Cour_Id, cour_name, ShimpmentType, WeightSlab, cn_number, ShipmentTypeID, client_id, 
    //            ClientName, ClientStatus, RBIExclude, ShipmentCategory,Total_Amount, Total_Weight, RateID, OldRateID,
    //            ClientAcntOpen, CodeType, RbiClinetID, Emp_No, OldIncentive, NewIncentive, FinalIncentive, Create_By, Created_Date, Year, Month)
    //            VALUES
    //            (@stationId, @courierId, @courierName, @ShimpmentType, @WeightSlab, @CnNumber, @ShipmentTypeID, @Client_ID,
    //            @ClientName, @ClientStatus, @RBIExclude, @ShipmentCategory,@TotalAmt, @TotalWeight, @RateID, @OldRateID,
    //            @ClientAcntOpen, @CodeType, @RbiClinetID, @Emp_No, @OldIncentive, @NewIncentive, @FinalIncentive, 
    //            @CreateBy, @CreateDate, @year, @month);";

    //            await con.ExecuteAsync(query, chunkedData.Select(x => new
    //            {
    //                stationId = x.Station_Id,
    //                courierId = x.Cour_Id,
    //                courierName = x.cour_name,
    //                ShimpmentType = x.ShipmentType,
    //                WeightSlab = x.WeightSlab,
    //                CnNumber = x.cn_number,
    //                ShipmentTypeID = x.shipment_type_id,
    //                Client_ID = x.client_id,
    //                ClientName = x.ClientName,
    //                ClientStatus = x.ClientStatus,
    //                RBIExclude = x.RBIExclude,
    //                ShipmentCategory = x.ShipmentCategory,
    //                TotalAmt = x.Total_Amount,
    //                TotalWeight = x.Total_Weight,
    //                RateID = x.RateID,
    //                OldRateID = x.OldRateID,
    //                ClientAcntOpen = x.ClientAcntOpen,
    //                CodeType = x.CodeType,
    //                RbiClinetID = x.RBIClinetID,
    //                Emp_No = x.Emp_No,
    //                OldIncentive = x.OldIncentive,
    //                NewIncentive = x.NewIncentive,
    //                FinalIncentive = x.FinalIncentive,
    //                CreateBy = StateHelper.userid,
    //                CreateDate = x.CreatedDate,
    //                year = x.Year,
    //                month = x.Month
    //            }), transaction: Inserttrans, commandTimeout: int.MaxValue);

    //            Inserttrans.Commit();
    //        }

    //        return true;
    //    }
    //    catch (Exception ex)
    //    {
    //        Console.WriteLine("153 Records");
    //        Inserttrans?.Rollback();
    //        throw;
    //    }
    //    finally
    //    {
    //        await con.CloseAsync();
    //    }
    //}
    private async Task<bool> CalculateCommissionOPS_Staff()
    {
        /*Calculate And Save Commission 2,3,4 RateID*/
        var con = new MySqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["connectionstring"].ConnectionString);
        await con.OpenAsync();

        var TotalWeightStationWise = con.QueryAsync<TotalWeightLocationWise>(@"SELECT lm1.GlLocationId,l.LocationName,SUM(com.No_Of_Shipment) AS No_Of_Shipment
,SUM(com.No_Of_Pieces) AS No_Of_Pieces,SUM(com.Total_Weight) AS Total_Weight,com.RateID
 FROM lcs_hr.hr_olecommission com
 INNER JOIN hr_locationMapping lm1 ON com.StationId=lm1.BStationId
 INNER JOIN lcs_setup.locations l ON lm1.GlLocationId=l.LocationID
 WHERE `ComYear` = @year AND `ComMonth` = @month AND `StationId` IN  @station
 AND `RateID`  IN (2,3,4) GROUP BY lm1.GlLocationId, RateID ORDER BY RateID ASC ;", new { @year = _year, @month = _month, @station = stationsIDS }, commandTimeout: int.MaxValue).Result;

        await con.CloseAsync();
        if (TotalWeightStationWise.ToList().Count > 0)
        {
            List<OLECommissionPerKG> dtList = new List<OLECommissionPerKG>();
            foreach (var item in TotalWeightStationWise.ToList())
            {
                var rateObj = dt_rates.AsEnumerable().FirstOrDefault(x => x.Field<int>("RateID") == item.RateID);
                if (rateObj != null)
                {
                    OLECommissionPerKG objPerKG = new OLECommissionPerKG();
                    int glLocID = item.GlLocationId;
                    int rateID = item.RateID;
                    var totalweight = item.Total_Weight;
                    var rate = rateObj.Field<decimal>("Rate");
                    var finalAmt = totalweight * rate;
                    objPerKG.GlLocationId = glLocID;
                    objPerKG.RateID = rateID;
                    objPerKG.oleCommission = finalAmt;

                    dtList.Add(objPerKG);
                }
            }

            bool result = await SaveOLECommissionAfterProcess(dtList, "2,3,4", true);
            return result;
        }
        else
        {
            return false;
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
                 AND r.citycode IN (@cityId) AND RateID = 5
                 GROUP BY a.StationId,a.CourierId,a.`RateID` 
                 ORDER BY RateID;", new { @year = _year, @month = _month, @cityId = dropDownCity.SelectedValue.ToString() }, commandTimeout: int.MaxValue).Result;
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
                        WHERE a.`ComMonth`= @month AND a.`ComYear`= @year AND ifnull(c.CodeType,0) NOT IN (3,10,11) AND b.`Code`= @cityId AND a.`RateID` = 1
                        GROUP BY a.StationId,a.CourierId,a.`RateID`;", new { @year = _year, @month = _month, @cityId = dropDownCity.SelectedValue.ToString() }, commandTimeout: int.MaxValue).Result;
        LeopardsTotalWeightRateWise.AddRange(rs);


        await con.CloseAsync();
        if (LeopardsTotalWeightRateWise.ToList().Count > 0)
        {
            List<OLECommissionPerKG> dtList = new List<OLECommissionPerKG>();
            foreach (var item in LeopardsTotalWeightRateWise.ToList())
            {
                var rateObj = dt_rates.AsEnumerable().FirstOrDefault(x => x.Field<int>("RateID") == item.RateID);
                if (rateObj != null)
                {
                    OLECommissionPerKG objPerKG = new OLECommissionPerKG();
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
                        WHERE a.`ComMonth`= @month AND a.`ComYear`= @year AND ifnull(c.CodeType,0) Not IN (3,9) AND b.`Code`= @cityId AND a.`RateID` = 8
                        GROUP BY a.StationId,a.CourierId,a.`RateID`;", new { @year = _year, @month = _month, @cityId = dropDownCity.SelectedValue.ToString() }, commandTimeout: int.MaxValue).Result;

        await con.CloseAsync();
        if (LeopardsTotalShipments.ToList().Count > 0)
        {
            List<OLECommissionPerKG> dtList = new List<OLECommissionPerKG>();
            foreach (var item in LeopardsTotalShipments.ToList())
            {
                var rateObj = dt_rates.AsEnumerable().FirstOrDefault(x => x.Field<int>("RateID") == item.RateID);
                if (rateObj != null)
                {
                    OLECommissionPerKG objPerKG = new OLECommissionPerKG();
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
                        WHERE a.`ComMonth`= @month AND a.`ComYear`= @year AND ifnull(c.CodeType,0) IN (9) AND b.`Code`= @cityId AND a.`RateID` IN (6,7,8)
                        GROUP BY a.StationId,a.CourierId,a.`RateID`;", new { @year = _year, @month = _month, @cityId = dropDownCity.SelectedValue.ToString() }, commandTimeout: int.MaxValue).Result;

        await con.CloseAsync();
        List<string> cour_ids = new List<string>();
        if (LeopardsTotalShipmentsProject.ToList().Count > 0)
        {
            List<OLECommissionPerKG> dtList = new List<OLECommissionPerKG>();
            foreach (var item in LeopardsTotalShipmentsProject.ToList())
            {
                OLECommissionPerKG objPerKG = new OLECommissionPerKG();
                int glLocID = item.GlLocationId;
                int rateID = item.RateID;
                string courierID = item.CourierID;
                var totalShipments = item.No_Of_Shipment;
                var rate = rateID == 6 ? Convert.ToDecimal(0.5) : rateID == 7 ? Convert.ToDecimal(0.25) : rateID == 8 ? 50 : 0;
                // var rate = rateID == 6 ? 0 : rateID == 7 ? 0 : rateID==8? 50:0;
                var finalAmt = totalShipments * rate;
                objPerKG.GlLocationId = glLocID;
                objPerKG.RateID = rateID;
                objPerKG.oleCommission = finalAmt;
                objPerKG.CourierID = item.CourierID;
                cour_ids.Add(item.CourierID);

                dtList.Add(objPerKG);
            }


            await con.ExecuteAsync(" DELETE FROM `hr_olecommissionprocess` WHERE `Year` = " + _year + " AND `Month` =" + _month + " AND GlLocationId IN (" + locationID + ")  AND CourierID IN @courID  AND FIND_IN_SET( `RateId`,'6,7,8');", new { @courID = cour_ids });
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
AND r.citycode IN (@cityId) AND RateID IN (11,12) 
GROUP BY a.StationId,a.CourierId,a.`RateID` 
ORDER BY RateID;", new { @year = _year, @month = _month, @cityId = dropDownCity.SelectedValue.ToString() }, commandTimeout: int.MaxValue).Result;

        await con.CloseAsync();
        if (LeopardsTotalShipments.ToList().Count > 0)
        {
            List<OLECommissionPerKG> dtList = new List<OLECommissionPerKG>();
            foreach (var item in LeopardsTotalShipments.ToList())
            {
                var rateObj = dt_rates.AsEnumerable().FirstOrDefault(x => x.Field<int>("RateID") == item.RateID);
                if (rateObj != null)
                {
                    OLECommissionPerKG objPerKG = new OLECommissionPerKG();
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
        //var con = new MySqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["MIS"].ConnectionString);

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
FROM lcs_hr.hr_rbi_incentive_detail a
INNER JOIN lcs_hr.hr_city b ON a.Station_id=b.station_id
INNER JOIN lcs_hr.hr_employeeroutecode c ON c.`citycode`=b.`Code` AND a.`Cour_Id`=c.`RouteCode` AND c.`ToDate` IS NULL
INNER JOIN lcs_hr.`hr_employeepersonaldetail` d ON c.`Emp_No`=d.`EMP_NO`
INNER JOIN lcs_hr.`hr_employeelocationdetails` e ON d.`EMP_NO`=e.`Emp_No` AND e.`ToDate` IS NULL
INNER JOIN lcs_setup.`locations` f ON e.`LocationId`=f.`LocationID`
                        WHERE a.`Month`= @month AND a.`Year`= @year 
                        AND ifnull(c.CodeType,0) Not IN (3,10,11) AND b.`Code`= @cityId AND a.`RateID` IN(84,85,86,87,88,89,90,91,92,93,94,95)
                        GROUP BY a.Station_id,a.Cour_Id,a.`RateID`;";
        var objRbiIncetive = await con.QueryAsync<OLECommissionPerKG>(query, new { @year = _year, @month = _month, @cityID = dropDownCity.SelectedValue.ToString() }, commandTimeout: int.MaxValue);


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

    public async Task<bool> SaveOLECommissionAfterProcess(List<OLECommissionPerKG> objOleComm, string rateID, bool delete)
    {
        var con = new MySqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["connectionstring"].ConnectionString);
        //var con = new MySqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["MIS"].ConnectionString);

        await con.OpenAsync();
        var trans = await con.BeginTransactionAsync();

        if (delete)
        {
            // await con.ExecuteAsync("DELETE FROM `hr_olecommissionprocess` WHERE `Year` = " + _year + " AND `Month` =" + _month + " AND GlLocationId IN (" + locationID + ")  AND FIND_IN_SET( `RateId`,'" + rateID + "');", transaction: trans);
            await con.ExecuteAsync("DELETE FROM `lcs_hr`.`hr_olecommissionprocess` WHERE `Year` = " + _year + " AND `Month` =" + _month + " AND GlLocationId IN (" + locationID + ")  AND FIND_IN_SET( `RateId`,'" + rateID + "');",
                commandTimeout: int.MaxValue, transaction: trans);
        }

        try
        {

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



    protected void ddlZone_SelectedIndexChanged(object sender, EventArgs e)
    {
        getCity();
    }
}

//public class EmployeeDetailsList
//    {
//    public int emp_no { get; set; }
//    public DateTime appoint_date { get; set; }
//}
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

public class CommissionPolicy
{
    public int RateID { get; set; }
    public string Type { get; set; }
    public int RateType { get; set; }
    public decimal Rate { get; set; }

}
public class OLECommissionPerKG
{
    public int GlLocationId { get; set; }
    public decimal oleCommission { get; set; }
    public int RateID { get; set; }
    public string CourierID { get; set; }
}

public class TotalWeightLocationWise
{
    public int GlLocationId { get; set; }
    public string LocationName { get; set; }
    public decimal Total_Amount { get; set; }
    public decimal Total_Weight { get; set; }
    public int No_Of_Shipment { get; set; }
    public int No_Of_Pieces { get; set; }
    public int RateID { get; set; }
    public string CourierID { get; set; }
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
    public string CreatedBy { get; set; }
    public string CreatedDate { get; set; }
    public int Year { get; set; }
    public int Month { get; set; }

    // Add By Hammad For RBI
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


