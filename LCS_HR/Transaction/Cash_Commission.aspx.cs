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

public partial class Cash_Commission : Page
{
    private int _month;
    private int _year;
    DateTime todate = new DateTime();
    DateTime fromdate = new DateTime();
    //string stationid = "";
    List<string> stationid = new List<string>();
    int startday = Convert.ToInt32(ConfigurationManager.AppSettings["CommissionStartDay"].ToString());
    int endday = Convert.ToInt32(ConfigurationManager.AppSettings["CommissionEndDay"].ToString());
    int monthDiff = Convert.ToInt32(ConfigurationManager.AppSettings["CommissionStartDiff"].ToString());
    DateTime tmpstartdt = new DateTime(); // _year, _month + monthDiff, _dayStart
    DateTime tmpenddt = new DateTime(); // _year, _month, _dayEnd
    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Cash Commission";
        DataRow dr = LCS.checkrights("003", "003", "009"); page_id = "003003009";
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
        getZone();
        //   BindCityCombo();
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

                int result = 0;
                int vasresult = 0;
                // int resultCredit = 0;
                //stationid = "";


                // Comment by Hammad Ali Shah
                //stationid = DAL.ExecuteScalar(con, CommandType.Text, "SELECT hc.station_id  FROM hr_city hc WHERE hc.Code=@citycode", new MySqlParameter("@citycode", dropDownCity.SelectedValue)).ToString();
                ////  stationid = "00789,01236,01124,01238,01237,00083,00085,00084,00135,01135,00670,00790,04000,00790";
                //if (string.IsNullOrEmpty(stationid))
                //{
                //    throw new ArgumentException("Station ID is not define for the selected city");
                //}

                var rs = con.QueryAsync<string>(@"SELECT DISTINCT `BStationId` FROM lcs_hr.`hr_locationmapping` lm 
WHERE lm.GlLocationId IN(SELECT l.LocationID FROM lcs_setup.locations l
WHERE l.BILLINGCITYID = (SELECT c.station_id FROM lcs_hr.hr_city c WHERE c.Code = @citycode)) AND BStationId IS NOT NULL; ", new { @citycode = dropDownCity.SelectedValue.ToString() }, commandTimeout: int.MaxValue).Result;
                foreach (var item in rs.ToList())
                {
                    stationid.Add(item);
                }
                if (stationid.Count == 0)
                {
                    throw new ArgumentException("Station ID is not define for the selected city");
                }





                //_transaction = con.BeginTransaction();
                //DeleteRecords(con);

                //below to lines comments instead b/ w

                List<CashConsimentsModel> listCash = ProcessRecords().Result;
                //  DataTable dtCredit = ProcessRecordsCreditConsignments();
                result = DataEntry(listCash, con).Result;


                List<VasConsimentsModel> listVas = ProcessRecordsVas().Result;

                vasresult = VasDataEntry(listVas, con).Result;


                //  resultCredit = DataEntryCredit(dtCredit, con);
                //_transaction.Commit();
                //message(result + " Cash Commission and " + vasresult + " VAS Commission Record(s) inserted", false);
                message(result + " Cash Commission and " + vasresult + " VAS Commission Record(s) inserted", false);
                //message(vasresult + " Record(s) inserted.", false);



            }
        }
        catch (ArgumentException ex)
        {

            message(ex.Message, true);
        }
        catch (MySqlException ex)
        {

            message("Database Error " + ex.Message, true);

        }
        catch (Exception ex)
        {

            ErrorLogger.LogError(ex);
            message("Unknown Error" + ex.Message, true);

        }
    }
    private void ValidatePage(MySqlConnection con)
    {
        if (LCS.IsProcessesClosed(con, _year, _month, dropDownCity.SelectedValue.Trim()))
        {
            throw new ArgumentException("You cannot run Commission Process for the selected month. All processes for selected month have been locked!");
        }
    }

    //old Method
    //    private async Task<List<CashConsimentsModel>>  ProcessRecords()
    //    {
    //        string GetDataquery = string.Empty;

    //        GetDataquery = $@" /* Modification Cash Comm qry 20231228.1412 */
    //  SELECT DISTINCT * 
    //FROM (    
    //  SELECT 
    //    a.cn_number,
    //    a.Station_id,
    //    a.billing_date,
    //    a.no_of_peices,
    //    a.weight,
    //    a.rate,
    //    a.amount - IFNULL(b.Insurance_Amount,0) AS Net_Amt,
    //    IFNULL(b.dec_value,0) AS dec_value,   
    //    CONCAT(ROUND((b.Insurance_Amount / b.dec_value) * 100, 2), '%') AS Insurance_Rate,
    //    b.Insurance_Amount AS Insurance_Premium_Amt,
    //    a.amount,
    //    IFNULL((IFNULL(b.Insurance_Amount,0) * 5 / 100),0) AS Insurance_Comm,
    //    a.shipment_type_id AS shipment_id,
    //    sc.code AS Shipment,
    //    a.dest_City_id,
    //    zc.color_zone AS Overnight_Zone,
    //    c.OVERLAND_ZONE AS Overland_Zone,
    //    a.cour_id,
    //    NOW() AS CreatedDate,
    //    CASE 
    //      WHEN a.shipment_type_id IN (2, 33, 42) THEN (3 * (a.weight / 1000))
    //      ELSE 0
    //    END AS EconomyCommission,
    //    CASE 
    //      WHEN a.shipment_type_id IN (3, 8) THEN (1.5 * (a.weight / 1000))
    //      ELSE 0
    //    END AS OverlandCommission,
    //    CASE 
    //      WHEN a.shipment_type_id IN (1, 9, 17, 18, 19) THEN
    //        CASE
    //          WHEN a.weight <= 1000 THEN 3
    //          ELSE 5 * (a.weight / 1000)
    //        END
    //      ELSE 0
    //    END AS OvernightDoxCommission,
    //    CASE
    //      WHEN a.shipment_type_id IN (1, 9, 17, 18, 19) THEN
    //        CASE
    //          WHEN a.weight <= 1000 THEN 'Dox'
    //          ELSE 'Overnight'
    //        END
    //      ELSE ''
    //    END AS ShipmentType,
    //    CASE
    //      WHEN a.shipment_type_id IN (10, 20) THEN
    //        8
    //      ELSE 0
    //    END AS FlyerCommision,
    //    CASE
    //      WHEN a.shipment_type_id = 48 THEN
    //        8
    //      ELSE 0
    //    END AS AllInOneCommision,
    //    CASE
    //      WHEN a.shipment_type_id = 49 THEN
    //        8
    //      ELSE 0
    //    END AS DocumentCareCommision,
    //    CASE
    //      WHEN a.shipment_type_id IN (27, 28) THEN
    //        10
    //      ELSE 0
    //    END AS MofaCommision,
    //    CASE
    //      WHEN a.shipment_type_id IN (7, 31, 34) THEN
    //        200
    //      ELSE 0
    //    END AS IntDoxCommision,
    //    CASE
    //      WHEN a.shipment_type_id IN (6, 30) THEN
    //        300
    //      ELSE 0
    //    END AS IntParcelCommision,
    //    CASE
    //      WHEN a.shipment_type_id = 47 THEN
    //        250
    //      ELSE 0
    //    END AS IntEconomyCommision,
    //   CASE
    //      WHEN a.shipment_type_id = 21 THEN
    //        4
    //      ELSE 0
    //   END AS LeopardBoxCZ1KG,
    //    CASE
    //      WHEN a.shipment_type_id = 22 THEN
    //        8
    //      ELSE 0
    //   END AS LeopardBoxCZ2KG,
    //     CASE
    //      WHEN a.shipment_type_id = 23 THEN
    //        20
    //      ELSE 0
    //   END AS LeopardBoxCZ5KG,
    //     CASE
    //      WHEN a.shipment_type_id = 24 THEN
    //        40
    //      ELSE 0
    //   END AS LeopardBoxCZ10KG,
    //     CASE
    //      WHEN a.shipment_type_id = 32 THEN
    //        60
    //      ELSE 0
    //   END AS LeopardBoxCZ15KG,
    //     CASE
    //      WHEN a.shipment_type_id = 25 THEN
    //        100
    //      ELSE 0
    //   END AS LeopardBoxCZ25KG,
    //     0 AS RetailCOD,
    //      CASE
    //      WHEN a.shipment_type_id = 4 THEN
    //        0.03 * a.amount
    //      ELSE 0
    //    END AS GiftWiftCommision,
    //	m.mtd_code,
    //    CASE
    //      WHEN m.mtd_time_id IN (1, 2, 3, 4, 5, 6, 7, 11) AND (a.weight / 1000) <= 2 THEN 3
    //      WHEN m.mtd_time_id IN (1, 2, 3, 4, 5, 6, 7, 11) AND (a.weight / 1000) > 2 AND (a.weight / 1000) <= 5 THEN 15
    //      WHEN m.mtd_time_id IN (1, 2, 3, 4, 5, 6, 7, 11) AND (a.weight / 1000) > 5 AND (a.weight / 1000) <= 10 THEN 30
    //      WHEN m.mtd_time_id IN (1, 2, 3, 4, 5, 6, 7, 11) AND (a.weight / 1000) > 10 AND (a.weight / 1000) <= 15 THEN 45
    //      WHEN m.mtd_time_id IN (1, 2, 3, 4, 5, 6, 7, 11) AND (a.weight / 1000) > 15  THEN 75
    //      ELSE 0
    //    END AS MTDCommission
    //  FROM lcs_billing.billing_details a   
    //  LEFT JOIN lcs_billing.shipment_codes sc ON a.shipment_type_id = sc.shipment_code_id   
    //  LEFT JOIN lcs.city c ON a.dest_City_id = c.CITY_ID  
    //  LEFT JOIN zone_color zc ON zc.city_id = c.ZONE_ID   
    //  LEFT JOIN lcs.booking_info b ON a.cn_number = b.CN_NUMBER AND b.is_deleted = 0  
    //  LEFT JOIN lcs.rms_mtd_booking m ON a.cn_number = m.cn_number
    //  WHERE a.Billing_Type = 'CASH'   
    //    AND a.BILLING_DATE BETWEEN  @todate AND @fromdate
    //    AND a.Amount != 0  
    //    AND a.is_deleted = 0   
    //    AND a.station_id = '{stationid}'

    //  UNION  

    //  SELECT 
    //    a.cn_number, 
    //    a.Station_id,
    //    a.billing_date,
    //    a.no_of_peices, 
    //    a.weight, 
    //    a.rate,   
    //    a.amount - IFNULL(b.Insurance_Amount,0) AS Net_Amt,
    //    IFNULL(b.dec_value,0) AS dec_value,
    //    CONCAT(ROUND((b.Insurance_Amount / b.dec_value) * 100, 2), '%') AS Insurance_Rate,
    //    b.Insurance_Amount AS Insurance_Premium_Amt,
    //    a.amount,
    //    IFNULL((IFNULL(b.Insurance_Amount,0) * 5 / 100),0) AS Insurance_Comm, 
    //    a.shipment_type_id AS shipment_id,
    //    sc.code AS Shipment,
    //    a.dest_City_id,
    //    zc.color_zone AS Overnight_Zone,
    //    c.OVERLAND_ZONE AS Overland_Zone,
    //    a.cour_id,
    //    NOW() AS CreatedDate,
    //    CASE 
    //      WHEN a.shipment_type_id IN (2, 33, 42) THEN (3 * (a.weight / 1000))
    //      ELSE 0
    //    END AS EconomyCommission,
    //    CASE 
    //      WHEN a.shipment_type_id IN (3, 8) THEN (1.5 * (a.weight / 1000))
    //      ELSE 0
    //    END AS OverlandCommission,
    //    CASE 
    //      WHEN a.shipment_type_id IN (1, 9, 17, 18, 19) THEN
    //        CASE
    //          WHEN a.weight <= 1000 THEN 3
    //          ELSE 5 * (a.weight / 1000)
    //        END
    //      ELSE 0
    //    END AS OvernightDoxCommission,
    //    CASE
    //      WHEN a.shipment_type_id IN (1, 9, 17, 18, 19) THEN
    //        CASE
    //          WHEN a.weight <= 1000 THEN 'Dox'
    //          ELSE 'Overnight'
    //        END
    //      ELSE ''
    //    END AS ShipmentType,
    //    CASE
    //      WHEN a.shipment_type_id IN (10, 20) THEN
    //        8
    //      ELSE 0
    //    END AS FlyerCommision,
    //    CASE
    //      WHEN a.shipment_type_id = 48 THEN
    //        8
    //      ELSE 0
    //    END AS AllInOneCommision,
    //    CASE
    //      WHEN a.shipment_type_id = 49 THEN
    //        8
    //      ELSE 0
    //    END AS DocumentCareCommision,
    //    CASE
    //      WHEN a.shipment_type_id IN (27, 28) THEN
    //        10
    //      ELSE 0
    //    END AS MofaCommision,
    //    CASE
    //      WHEN a.shipment_type_id IN (7, 31, 34) THEN
    //        200
    //      ELSE 0
    //    END AS IntDoxCommision,
    //    CASE
    //      WHEN a.shipment_type_id IN (6, 30) THEN
    //        300
    //      ELSE 0
    //    END AS IntParcelCommision,
    //    CASE
    //      WHEN a.shipment_type_id = 47 THEN
    //        250
    //      ELSE 0
    //    END AS IntEconomyCommision,
    //   CASE
    //      WHEN a.shipment_type_id = 21 THEN
    //        4
    //      ELSE 0
    //   END AS LeopardBoxCZ1KG,
    //   CASE
    //      WHEN a.shipment_type_id = 22 THEN
    //        8
    //      ELSE 0
    //   END AS LeopardBoxCZ2KG,
    //     CASE
    //      WHEN a.shipment_type_id = 23 THEN
    //        20
    //      ELSE 0
    //   END AS LeopardBoxCZ5KG,
    //     CASE
    //      WHEN a.shipment_type_id = 24 THEN
    //        40
    //      ELSE 0
    //   END AS LeopardBoxCZ10KG,
    //     CASE
    //      WHEN a.shipment_type_id = 32 THEN
    //        60
    //      ELSE 0
    //   END AS LeopardBoxCZ15KG,
    //     CASE
    //      WHEN a.shipment_type_id = 25 THEN
    //        100
    //      ELSE 0
    //   END AS LeopardBoxCZ25KG,
    //     0 AS RetailCOD,
    //    CASE
    //      WHEN a.shipment_type_id = 4 THEN
    //        0.03 * a.amount
    //      ELSE 0
    //    END AS GiftWiftCommision,
    //    m.mtd_code,
    //    CASE
    //      WHEN m.mtd_time_id IN (1, 2, 3, 4, 5, 6, 7, 11) AND (a.weight / 1000) <= 2 THEN 3
    //      WHEN m.mtd_time_id IN (1, 2, 3, 4, 5, 6, 7, 11) AND (a.weight / 1000) > 2 AND (a.weight / 1000) <= 5 THEN 15
    //      WHEN m.mtd_time_id IN (1, 2, 3, 4, 5, 6, 7, 11) AND (a.weight / 1000) > 5 AND (a.weight / 1000) <= 10 THEN 30
    //      WHEN m.mtd_time_id IN (1, 2, 3, 4, 5, 6, 7, 11) AND (a.weight / 1000) > 10 AND (a.weight / 1000) <= 15 THEN 45
    //      WHEN m.mtd_time_id IN (1, 2, 3, 4, 5, 6, 7, 11) AND (a.weight / 1000) > 15  THEN 75
    //      ELSE 0
    //    END AS MTDCommission
    //  FROM lcs_billing.billing_details_hist a   
    //  LEFT JOIN lcs_billing.shipment_codes sc ON a.shipment_type_id = sc.shipment_code_id   
    //  LEFT JOIN lcs.city c ON a.dest_City_id = c.CITY_ID  
    //  LEFT JOIN zone_color zc ON zc.city_id = c.ZONE_ID   
    //  LEFT JOIN lcs.booking_info b ON a.cn_number = b.CN_NUMBER AND b.is_deleted = 0  
    //  LEFT JOIN lcs.rms_mtd_booking m ON a.cn_number = m.cn_number
    //  WHERE a.Billing_Type = 'CASH'   
    //    AND a.BILLING_DATE BETWEEN  @todate AND @fromdate
    //    AND a.Amount != 0  
    //    AND a.is_deleted = 0   
    //    AND a.station_id = '{stationid}' 
    //) AS xb

    //UNION

    //SELECT   
    //  a.CN_NUMBER,
    //  a.origin_id,
    //  a.Book_date,
    //  a.pcs,
    //  a.weight,
    //  a.Rate,
    //  a.leopard_total_Charges - a.Ins_Amount AS Net_Amt,
    //  a.dec_value,
    //  CONCAT(ROUND((a.Ins_Amount / a.dec_value) * 100, 2), '%') AS Insurance_Rate,
    //  a.Ins_Amount AS Insurance_Premium_Amt,
    //  a.leopard_total_Charges,
    //  (a.Ins_Amount * 5 / 100) AS Insurance_Comm,
    //  99 AS shipment_id,
    //  CASE 
    //    WHEN a.shipment_type = 'OVERNIGHT' THEN 'O' 
    //    WHEN a.shipment_type = 'DETAIN' THEN 'V' 
    //    ELSE '' 
    //  END AS Shipment,
    //  LPAD(a.dest_id, 5, 0) AS dest_id,
    //  '' AS Overnight_Zone,
    //  '' AS Overland_Zone,
    //  LPAD(a.cour_id, 5, 0) AS cour_id,
    //  a.activity,
    //   0 AS EconomyCommission,
    //   0 AS OverlandCommission,
    //   0 AS OvernightDoxCommission,
    //   '' AS ShipmentType,
    //   0 AS FlyerCommision,
    //   0 AS AllInOneCommision,
    //   0 AS DocumentCareCommision,
    //   0 AS MofaCommision,
    //   0 AS IntDoxCommision,
    //   0 AS IntParcelCommision,
    //   0 AS IntEconomyCommision,
    //   0 AS LeopardBoxCZ1KG,
    //   0 AS LeopardBoxCZ2KG,
    //   0 AS LeopardBoxCZ5KG,
    //   0 AS LeopardBoxCZ10KG,
    //   0 AS LeopardBoxCZ15KG,
    //   0 AS LeopardBoxCZ25KG,
    //   CASE
    //    WHEN 99 = 99 THEN (5 * (a.weight / 1000))
    //    ELSE 0
    //   END AS RetailCOD,
    //   0 AS GiftWiftCommision,
    //    m.mtd_code,
    //    CASE
    //      WHEN m.mtd_time_id IN (1, 2, 3, 4, 5, 6, 7, 11) AND (a.weight / 1000) <= 2 THEN 3
    //      WHEN m.mtd_time_id IN (1, 2, 3, 4, 5, 6, 7, 11) AND (a.weight / 1000) > 2 AND (a.weight / 1000) <= 5 THEN 15
    //      WHEN m.mtd_time_id IN (1, 2, 3, 4, 5, 6, 7, 11) AND (a.weight / 1000) > 5 AND (a.weight / 1000) <= 10 THEN 30
    //      WHEN m.mtd_time_id IN (1, 2, 3, 4, 5, 6, 7, 11) AND (a.weight / 1000) > 10 AND (a.weight / 1000) <= 15 THEN 45
    //      WHEN m.mtd_time_id IN (1, 2, 3, 4, 5, 6, 7, 11) AND (a.weight / 1000) > 15  THEN 75
    //      ELSE 0
    //    END AS MTDCommission
    //FROM lcs.rms_cod_booking a
    //-- LEFT JOIN lcs.rms_vas_booking_detail v ON a.CN_NUMBER = v.cn_number
    //LEFT JOIN lcs.rms_mtd_booking m ON a.cn_number = m.cn_number
    //WHERE 
    //  a.origin_id = '{stationid}'
    //  AND a.is_deleted = 0
    //  AND a.status <> 'CL'  
    //  AND a.Book_date BETWEEN  @todate AND @fromdate;";

    //        //        GetDataquery = $@" /* Modification Cash Comm qry 20231228.1412 */
    //        //  SELECT DISTINCT * FROM (    
    //        //  SELECT 
    //        //  a.cn_number,
    //        //  a.Station_id,
    //        //  a.billing_date,
    //        //  a.no_of_peices,
    //        //  a.weight,
    //        //  a.rate,
    //        ///* Change after Insurance Policy
    //        // (a.amount - (IFNULL(b.dec_value,0)*IFNULL(b.insurance_value,0))/100) AS Net_Amt,
    //        // */
    //        //a.amount - IFNULL(b.Insurance_Amount,0) AS Net_Amt,
    //        //  IFNULL(b.dec_value,0) AS dec_value,   
    //        ///* Change after Insurance Policy  
    //        //  CONCAT (IFNULL(b.insurance_value,0),'%') Insurance_Rate,
    //        //*/  
    //        //CONCAT (ROUND((b.Insurance_Amount/b.dec_value)*100,2),'%') AS Insurance_Rate,

    //        //  /* Change after Insurance Policy
    //        //(IFNULL(b.dec_value,0)*IFNULL(b.insurance_value,0))/100 AS Insurance_Premium_Amt,
    //        //*/
    //        //b.Insurance_Amount AS Insurance_Premium_Amt,
    //        //a.amount,
    //        ///* Change after Insurance Policy
    //        //IFNULL((((IFNULL(b.dec_value,0)*IFNULL(b.insurance_value,0))/100) * 12/100),0) AS Insurance_Comm,
    //        //*/
    //        //IFNULL((IFNULL(b.Insurance_Amount,0) * 12/100),0) AS Insurance_Comm,



    //        //a.shipment_type_id AS shipment_id,
    //        // sc.code Shipment
    //        // ,a.dest_City_id,
    //        // zc.color_zone Overnight_Zone,
    //        // c.OVERLAND_ZONE Overland_Zone,
    //        // a.cour_id,NOW() AS CreatedDate   
    //        // FROM billing_details a   
    //        // LEFT JOIN shipment_codes sc ON a.shipment_type_id=sc.shipment_code_id   
    //        // LEFT JOIN lcs.city c ON a.dest_City_id = c.CITY_ID  
    //        // LEFT JOIN zone_color zc ON zc.city_id = c.ZONE_ID   
    //        // LEFT JOIN lcs.booking_info b ON a.cn_number=b.CN_NUMBER AND b.is_deleted=0  
    //        // WHERE   a.Billing_Type = 'CASH'   
    //        // AND a.BILLING_DATE BETWEEN     @todate AND @fromdate  
    //        // AND a.Amount != 0  
    //        // AND a.is_deleted=0   
    //        // AND  a.station_id = '{stationid}'
    //        // UNION  
    //        // SELECT 
    //        // a.cn_number, 
    //        // a.Station_id,
    //        // a.billing_date,
    //        // a.no_of_peices, 
    //        // a.weight, 
    //        // a.rate,   
    //        ///* Change after Insurance Policy
    //        // (a.amount - (IFNULL(b.dec_value,0)*IFNULL(b.insurance_value,0))/100) AS Net_Amt,
    //        // */
    //        //a.amount - IFNULL(b.Insurance_Amount,0) AS Net_Amt,
    //        // IFNULL(b.dec_value,0) AS dec_value,
    //        // /* Change after Insurance Policy  
    //        //  CONCAT (IFNULL(b.insurance_value,0),'%') Insurance_Rate,
    //        //*/  
    //        //CONCAT (ROUND((b.Insurance_Amount/b.dec_value)*100,2),'%') AS Insurance_Rate,

    //        ///* Change after Insurance Policy 
    //        // (IFNULL(b.dec_value,0)*IFNULL(b.insurance_value,0))/100 AS Insurance_Premium_Amt,
    //        //  */
    //        // b.Insurance_Amount AS Insurance_Premium_Amt,
    //        // a.amount,
    //        ///* Change after Insurance Policy 
    //        // IFNULL((((IFNULL(b.dec_value,0)*IFNULL(b.insurance_value,0))/100) * 12/100),0) AS Insurance_Comm,
    //        // */
    //        //IFNULL((IFNULL(b.Insurance_Amount,0) * 12/100),0) AS Insurance_Comm, 

    //        // a.shipment_type_id AS shipment_id,
    //        // sc.code Shipment  ,
    //        // a.dest_City_id,
    //        // zc.color_zone Overnight_Zone,
    //        // c.OVERLAND_ZONE Overland_Zone,
    //        // a.cour_id,
    //        // NOW() AS CreatedDate
    //        //    FROM billing_details_hist a   
    //        //    LEFT JOIN shipment_codes sc ON a.shipment_type_id=sc.shipment_code_id   
    //        //    LEFT JOIN lcs.city c ON a.dest_City_id = c.CITY_ID  
    //        //    LEFT JOIN zone_color zc ON zc.city_id = c.ZONE_ID   
    //        //    LEFT JOIN lcs.booking_info b ON a.cn_number=b.CN_NUMBER AND b.is_deleted=0  
    //        //    WHERE   a.Billing_Type = 'CASH'   
    //        //    AND a.BILLING_DATE BETWEEN     @todate AND @fromdate
    //        //    AND a.Amount != 0  
    //        //    AND a.is_deleted=0   
    //        //    AND  a.station_id = '{stationid}' )     AS xb     
    //        //    UNION    
    //        //    SELECT   
    //        //    a.CN_NUMBER,
    //        //    a.origin_id,
    //        //    a.Book_date,
    //        //    a.pcs,
    //        //    a.weight,
    //        //    a.Rate,
    //        //    a.leopard_total_Charges-a.Ins_Amount AS Net_Amt,
    //        //    a.dec_value,
    //        //    CONCAT (ROUND((a.Ins_Amount/a.dec_value)*100,2),'%') AS Insurance_Rate,
    //        //    a.Ins_Amount AS Insurance_Premium_Amt,
    //        //    a.leopard_total_Charges,
    //        //(a.Ins_Amount * 12 / 100) AS Insurance_Comm,
    //        //99 AS shipment_id,
    //        //CASE WHEN a.shipment_type = 'OVERNIGHT' THEN 'O' WHEN a.shipment_type = 'DETAIN' THEN 'V' ELSE '' END AS Shipment,
    //        //LPAD(a.dest_id, 5, 0) dest_id,
    //        //'' AS 'Overnight_Zone',
    //        //'' AS 'Overland_Zone',
    //        //LPAD(a.cour_id, 5, 0) AS cour_id,
    //        //a.activity
    //        //FROM lcs.rms_cod_booking a
    //        //WHERE 
    //        //a.origin_id= '{stationid}'
    //        //  AND a.is_deleted=0
    //        //  AND a.status <> 'CL'  
    //        //  AND a.Book_date BETWEEN @todate AND @fromdate
    //        //  ;
    //        //  ";
    //        //        GetDataquery = $@"
    //        //SELECT DISTINCT * FROM (

    //        //SELECT a.cn_number, a.Station_id,a.billing_date,a.no_of_peices, a.weight, a.rate, 
    //        //(a.amount - (IFNULL(b.dec_value,0)*IFNULL(b.insurance_value,0))/100) AS Net_Amt,
    //        //IFNULL(b.dec_value,0) AS dec_value,
    //        //CONCAT (IFNULL(b.insurance_value,0),'%') Insurance_Rate,
    //        //(IFNULL(b.dec_value,0)*IFNULL(b.insurance_value,0))/100 AS Insurance_Premium_Amt,
    //        //a.amount, 
    //        //IFNULL((((IFNULL(b.dec_value,0)*IFNULL(b.insurance_value,0))/100) * 12/100),0) AS Insurance_Comm,
    //        //a.shipment_type_id AS shipment_id, sc.code Shipment
    //        //,a.dest_City_id,  zc.color_zone Overnight_Zone, c.OVERLAND_ZONE Overland_Zone, a.cour_id,NOW() AS CreatedDate 
    //        //FROM billing_details a 
    //        //LEFT JOIN shipment_codes sc ON a.shipment_type_id=sc.shipment_code_id 
    //        //LEFT JOIN lcs.city c ON a.dest_City_id = c.CITY_ID
    //        //LEFT JOIN zone_color zc ON zc.city_id = c.ZONE_ID 
    //        //LEFT JOIN lcs.booking_info b ON a.cn_number=b.CN_NUMBER AND b.is_deleted=0
    //        //WHERE 
    //        //a.Billing_Type = 'CASH' 
    //        //AND a.BILLING_DATE BETWEEN @todate AND @fromdate AND a.Amount != 0  AND a.is_deleted=0 
    //        //AND  a.station_id = '{stationid}'


    //        //UNION
    //        //SELECT a.cn_number, a.Station_id,a.billing_date,a.no_of_peices, a.weight, a.rate, 
    //        //(a.amount - (IFNULL(b.dec_value,0)*IFNULL(b.insurance_value,0))/100) AS Net_Amt,
    //        //IFNULL(b.dec_value,0) AS dec_value,
    //        //CONCAT (IFNULL(b.insurance_value,0),'%') Insurance_Rate,
    //        //(IFNULL(b.dec_value,0)*IFNULL(b.insurance_value,0))/100 AS Insurance_Premium_Amt,
    //        //a.amount, 
    //        //IFNULL((((IFNULL(b.dec_value,0)*IFNULL(b.insurance_value,0))/100) * 12/100),0) AS Insurance_Comm,
    //        //a.shipment_type_id AS shipment_id, sc.code Shipment
    //        //,a.dest_City_id,  zc.color_zone Overnight_Zone, c.OVERLAND_ZONE Overland_Zone, a.cour_id,NOW() AS CreatedDate 
    //        //FROM billing_details_hist a 
    //        //LEFT JOIN shipment_codes sc ON a.shipment_type_id=sc.shipment_code_id 
    //        //LEFT JOIN lcs.city c ON a.dest_City_id = c.CITY_ID
    //        //LEFT JOIN zone_color zc ON zc.city_id = c.ZONE_ID 
    //        //LEFT JOIN lcs.booking_info b ON a.cn_number=b.CN_NUMBER AND b.is_deleted=0
    //        //WHERE 
    //        //a.Billing_Type = 'CASH' 
    //        //AND a.BILLING_DATE BETWEEN @todate AND @fromdate AND a.Amount != 0  AND a.is_deleted=0 
    //        //AND  a.station_id = '{stationid}'
    //        //) AS xb 

    //        //UNION

    //        //SELECT 
    //        //a.CN_NUMBER,
    //        //a.origin_id,
    //        //a.Book_date,
    //        //a.pcs,
    //        //a.weight,
    //        //a.Rate,
    //        //a.leopard_total_Charges-a.Ins_Amount AS Net_Amt,
    //        //a.dec_value,
    //        //CONCAT (ROUND((a.Ins_Amount/a.dec_value)*100,2),'%') AS Insurance_Rate,

    //        //a.Ins_Amount AS Insurance_Premium_Amt,
    //        //a.leopard_total_Charges,
    //        //(a.Ins_Amount * 12 / 100) AS Insurance_Comm,
    //        //99 AS shipment_id,
    //        //CASE WHEN a.shipment_type = 'OVERNIGHT' THEN 'O' WHEN a.shipment_type = 'DETAIN' THEN 'V' ELSE '' END AS Shipment,
    //        //LPAD(a.dest_id, 5, 0) dest_id,
    //        //'' AS 'Overnight_Zone',
    //        //'' AS 'Overland_Zone',
    //        //LPAD(a.cour_id, 5, 0) AS cour_id,
    //        //  a.activity
    //        //  FROM lcs.rms_cod_booking a
    //        //WHERE a.origin_id='{stationid}'
    //        //AND a.is_deleted=0
    //        //AND a.status <> 'CL'
    //        //AND A.Book_date BETWEEN  @todate AND @fromdate ;";

    //        using (var con = new MySqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["LHR_Billing"].ConnectionString))
    //        {
    //           await con.OpenAsync();
    //          var cashConsimentData = await con.QueryAsync<CashConsimentsModel>(GetDataquery, new { @todate = todate, @fromdate = fromdate }, commandTimeout: int.MaxValue);

    //              await con.CloseAsync();
    //            return cashConsimentData.GroupBy(x => x.cn_number).Select(y => y.First()).ToList();
    //        }


    //    }

    private async Task<List<CashConsimentsModel>> ProcessRecords()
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
        AND a.BILLING_DATE  BETWEEN @todate AND @fromdate 
        AND a.Amount != 0  
         AND a.is_deleted=0  
         -- AND a.station_id = '{stationid}'
        AND a.station_id IN @stationid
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
        AND a.BILLING_DATE BETWEEN @todate AND @fromdate 
        AND a.Amount != 0  
         AND a.is_deleted=0  
         -- AND a.station_id = '{stationid}'
        AND a.station_id IN @stationid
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
        --  a.origin_id = '{stationid}'
        a.origin_id IN @stationid
          AND a.is_deleted = 0
          AND a.status <> 'CL'  
          AND a.express_id NOT IN (41,658)
          AND a.Book_date BETWEEN @todate AND @fromdate 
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
        -- da.express_city_id = {stationid}
        da.express_city_id IN @stationid
        AND da.ec_number NOT IN (41,658)
        AND da.ec_number IS NOT NULL AND da.ec_number <> 0  AND  da.ec_number <> ''  
        -- AND da.screen_type NOT IN ('RETURN', 'RETURN-RMS_ANDROID')
        AND da.created_date BETWEEN @todate AND @fromdate 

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
        AND b.Book_date BETWEEN @todate AND @fromdate 
        AND b.Amount != 0   
        -- AND b.station_id = '{stationid}'
        AND b.station_id IN @stationid
         AND b.shipment_type_id NOT IN (43,38)
        -- and b.shipment_type_id in (3,8,2,42,33)


        GROUP BY vas.CN_NUMBER) vas ON xb.cn_number=vas.CN_NUMBER
        ) AS CalculatedCommissions;";


        //List<CashConsimentsModel> cashConsimentData = new List<CashConsimentsModel>();

        using (var con = new MySqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["LHR_Billing"].ConnectionString))
        {
            await con.OpenAsync();
            var cashConsimentData = await con.QueryAsync<CashConsimentsModel>(GetDataquery, new { @todate = todate, @fromdate = fromdate, Stationid = @stationid }, commandTimeout: int.MaxValue);

            //cashConsimentData = con.Query<CashConsimentsModel>("CALL lcs_billing.GetCashShipments(@Todate, @Fromdate,@Stationid)",
            //                                                                   new { Todate = @todate, Fromdate = @fromdate, Stationid = @stationid },
            //                                                                    commandTimeout: int.MaxValue).ToList();


            await con.CloseAsync();
            return cashConsimentData.GroupBy(x => x.cn_number).Select(y => y.First()).ToList();
        }


    }

    private async Task<List<VasConsimentsModel>> ProcessRecordsVas()
    {
        string GetDataquery = string.Empty;

        //        GetDataquery = $@"SELECT
        //  base.Billing_Type,
        //  base.Cn_number,
        //  base.Station_id,
        //  base.Station,
        //  base.Zone,
        //  base.Delivery_Date,
        //  base.Delivery_Time,
        //  base.Client_id,
        //  base.Client_Name, 
        //  base.Shipment_id,
        //  base.Shipment_type,
        //  base.No_of_peices,
        //  base.Weight,
        //  base.Cour_id,
        //  base.Cour_Name,
        //  base.Status,
        //  base.Receiver_Name,
        //  base.Reason,

        //    base.Emp_No,
        //     base.Emp_Name,
        //     base.APPOINT_DATE,
        //     base.LEFT_DATE,
        //     base.CodeType,    

        //  base.Cnic_No,
        //  base.Arvl_Via,
        //    base.RateID,
        //  base.Category,
        //  base.Cnic_delivery,
        //  base.Delivery_Via,

        // -- Incentive eligibility flag
        //CASE
        //  WHEN base.Cnic_delivery = 'YES'
        //   AND base.Delivery_Via = 'MOBILE'
        //  THEN 'YES'
        //  ELSE 'NO'
        //END AS IncentivePayable,

        //-- Raw incentive rate from policy
        //base.Incentive AS IncentiveRate,

        //-- Final incentive calculation based on IncentivePayable
        //-- CASE
        //--  WHEN base.Cnic_delivery = 'YES'
        //--   AND base.Delivery_Via = 'MOBILE'
        //--  THEN base.Incentive
        //--  ELSE 0
        //-- END AS Final_Incentive
        //base.Incentive AS Final_Incentive


        //FROM (
        //  -- First Subquery: cod_download
        //  SELECT
        //    'E-Commerce' AS Billing_Type,
        //    a.cn_number AS Cn_number,
        //    a.DELIVERY_DATE AS Delivery_Date,
        //    a.DELIVERY_TIME AS Delivery_Time,
        //    c.client_id AS Client_id,
        //    c.shipment_name AS Client_Name,
        //    a.ARVL_DEST AS Station_id,
        //    ci.ZONE_NAME AS Zone,
        //    ci.CITY_NAME AS Station,
        //    c.shipment_type_id AS Shipment_id,
        //    s.shipment_type AS Shipment_type,
        //    c.booked_packet_no_piece AS No_of_peices,
        //    c.booked_packet_weight AS Weight,
        //    a.COURIER_ID AS Cour_id,
        //    a.Cour_Name AS Cour_Name,
        //    a.STATUS AS STATUS,
        //    a.RECEIVER_NAME AS Receiver_Name,
        //    a.REASON AS Reason,

        //    hr_rc.EMP_NO AS Emp_No,
        //     hr_ep.name AS Emp_Name,
        //     hr_ep.APPOINT_DATE AS APPOINT_DATE,
        //     hr_ep.LEFT_DATE AS LEFT_DATE,
        //     hr_cc.name AS CodeType,    

        //    a.cnic_no AS Cnic_No,
        //    a.ARVL_VIA AS Arvl_Via,
        //cv.RateID,
        //    -- cv.Category_Name_in_Policy AS Category,
        //    cv.Category AS Category,

        //    CASE
        //      WHEN a.cnic_no IN ( '0000000000000','1111111111111','9999999999999') THEN 'NO'
        //      WHEN LENGTH(TRIM(a.cnic_no)) = 13 AND a.cnic_no REGEXP '^[0-9]+$' THEN 'YES'
        //      ELSE 'NO'
        //    END AS Cnic_delivery,
        //    CASE 
        //      WHEN a.ARVL_VIA IN ('API', 'LMD') THEN 'MOBILE'
        //      ELSE 'Manual'
        //    END AS Delivery_Via,
        //    cv.Incentive
        //  FROM
        //    test.arival_dv_july_aug a
        //    INNER JOIN lcs_db.cod_download c ON a.cn_number = c.CN_NUMBER
        //    INNER JOIN lcs.city ci ON c.dest_city_id = ci.CITY_ID
        //    INNER JOIN lcs_billing.shipment_codes s ON c.shipment_type_id = s.shipment_code_id
        //    INNER JOIN lcs_db.client_vas cv ON c.client_id = cv.CLNT_ID

        //    INNER JOIN 
        //            lcs_hr.hr_city hr_c ON a.ARVL_DEST = hr_c.Station_Id
        //        LEFT JOIN 
        //            lcs_hr.hr_employeeroutecode hr_rc ON a.COURIER_ID = hr_rc.routecode AND hr_c.code = hr_rc.citycode
        //       INNER JOIN 
        //            lcs_hr.couriercodetype hr_cc ON hr_rc.CodeType = hr_cc.id 
        //       LEFT JOIN 
        //	    test.hr_employeepersonaldetail hr_ep ON hr_rc.Emp_No =  hr_ep.Emp_No
        //  WHERE
        //    a.DELIVERY_DATE BETWEEN @todate AND @fromdate
        //    AND a.ARVL_DEST = '{stationid}'
        //    -- AND a.COURIER_ID IN '00990'
        //    -- AND cv.category = 'E-Commerce Zero COD'
        //    AND a.STATUS = 'DV'
        //   AND hr_rc.todate IS NULL
        //   AND hr_cc.Id NOT IN (4,3,10,11)
        //    -- AND c.client_id IN (049676, 545237, 545238, 567515, 021298, 021314, 554908)

        //  UNION ALL

        //  -- Second Subquery: billing_details
        //  SELECT
        //    b.Billing_Type,
        //    a.cn_number AS Cn_number,
        //    a.DELIVERY_DATE AS Delivery_Date,
        //    a.DELIVERY_TIME AS Delivery_Time,
        //    b.client_id,

        //--    c.CLNT_NAME AS Client_Name,
        //  cv.CLNT_NAME AS   Client_Name,
        //    a.ARVL_DEST AS Station_id,
        //    ci.ZONE_NAME AS Zone,
        //    ci.CITY_NAME AS Station,
        //    b.shipment_type_id AS Shipment_id,
        //    s.shipment_type AS Shipment_type,
        //    b.no_of_peices AS No_of_peices,
        //    b.weight AS Weight,
        //    a.COURIER_ID AS Cour_id,
        //    a.Cour_Name AS Cour_Name,
        //    a.STATUS AS STATUS,
        //    a.RECEIVER_NAME AS Receiver_Name,
        //    a.REASON AS Reason,

        //    hr_rc.EMP_NO AS Emp_No,
        //     hr_ep.name AS Emp_Name,
        //     hr_ep.APPOINT_DATE AS APPOINT_DATE,
        //     hr_ep.LEFT_DATE AS LEFT_DATE,
        //     hr_cc.name AS CodeType,     

        //    a.cnic_no AS Cnic_No,
        //    a.ARVL_VIA AS Arvl_Via,
        //cv.RateID,
        //    -- cv.Category_Name_in_Policy AS Category,
        //    cv.Category AS Category,
        //    CASE 
        //      WHEN a.cnic_no IN ( '0000000000000','1111111111111','9999999999999') THEN 'NO'
        //      WHEN LENGTH(TRIM(a.cnic_no)) = 13 AND a.cnic_no REGEXP '^[0-9]+$' THEN 'YES'
        //      ELSE 'NO'
        //    END AS Cnic_delivery,
        //    CASE 
        //      WHEN a.ARVL_VIA IN ('API', 'LMD') THEN 'MOBILE' 
        //      ELSE 'Manual'
        //    END AS Delivery_Via,
        //    cv.Incentive
        //  FROM
        //    test.arival_dv_july_aug a
        //    INNER JOIN lcs_billing_download.billing_details b ON a.cn_number = b.CN_NUMBER AND b.is_deleted=0
        //    -- for MIS7
        //--    INNER JOIN lcs_billing_download.client c ON b.client_id = c.CLNT_ID AND b.station_id = c.City_id
        //    -- for central 
        //    INNER JOIN lcs_billing.client c ON b.client_id = c.CLNT_ID AND b.station_id = c.City_id

        //    INNER JOIN lcs_billing.shipment_codes s ON b.shipment_type_id = s.shipment_code_id
        //    INNER JOIN lcs.city ci ON a.ARVL_DEST = ci.CITY_ID
        //    INNER JOIN lcs_db.client_vas cv ON b.client_id = cv.CLNT_ID  AND b.Station_id = cv.City_id

        //    INNER JOIN 
        //            lcs_hr.hr_city hr_c ON a.ARVL_DEST = hr_c.Station_Id
        //        LEFT JOIN 
        //            lcs_hr.hr_employeeroutecode hr_rc ON a.COURIER_ID = hr_rc.routecode AND hr_c.code = hr_rc.citycode
        //       INNER JOIN 
        //            lcs_hr.couriercodetype hr_cc ON hr_rc.CodeType = hr_cc.id 
        //       LEFT JOIN 
        //	    test.hr_employeepersonaldetail hr_ep ON hr_rc.Emp_No =  hr_ep.Emp_No
        //  WHERE
        //    a.DELIVERY_DATE BETWEEN   @todate AND @fromdate
        //    -- AND a.cn_number IN ('KI040544181','KI040544179')
        //    AND a.ARVL_DEST = '{stationid}'
        //    --     AND a.COURIER_ID IN '00990'
        //   --  AND a.COURIER_ID = '00006'
        //    -- AND cv.category NOT IN ('E-Commerce Zero COD')
        //    AND a.STATUS = 'dv'
        //    AND hr_rc.todate IS NULL
        //   AND hr_cc.Id NOT IN (4,3,10,11)
        //    /*
        //     AND b.client_id IN (
        //      000443,000620,001350,002178,002540,004371,004372,004373,004969,
        //      009677,009927,009961,018061,018261,018628,019954,020044,021210,
        //      044207,045157,045173,046013,046045,046214,046236,046463,046466,
        //      046470,046561,046568,046946,046947,046948,047234,047553,047554,
        //      047560,048299,048751,049077,049083,049084,049089,049098,049499,
        //      049576,049577,049599,070632,070633,080623,087162,090435,090608,
        //      090813,888751,888789
        //    )
        //    */
        //) base

        //GROUP BY base.Cn_number;";

        //        GetDataquery = $@"SELECT
        //  base.Billing_Type,
        //  base.Cn_number,
        //  base.Station_id,
        //  base.Station,
        //  base.Zone,
        //  base.Delivery_Date,
        //  base.Delivery_Time,
        //  base.Client_id,
        //  base.Client_Name, 
        //  base.Shipment_id,
        //  base.Shipment_type,
        //  base.No_of_peices,
        //  base.Weight,
        //  base.Cour_id,
        //  base.Cour_Name,
        //  base.Status,
        //  base.Receiver_Name,
        //  base.Reason,

        //    base.Emp_No,
        //     base.Emp_Name,
        //     base.APPOINT_DATE,
        //     base.LEFT_DATE,
        //     base.CodeType,    

        //  base.Cnic_No,
        //  base.Arvl_Via,
        //    base.RateID,
        //  base.Category,
        //  base.Cnic_delivery,
        //  base.Delivery_Via,

        // -- Incentive eligibility flag
        //CASE
        //  WHEN base.Cnic_delivery = 'YES'
        //   AND base.Delivery_Via = 'MOBILE'
        //  THEN 'YES'
        //  ELSE 'NO'
        //END AS IncentivePayable,

        //-- Raw incentive rate from policy
        //base.Incentive AS IncentiveRate,

        //-- Final incentive calculation based on IncentivePayable
        //-- CASE
        //--  WHEN base.Cnic_delivery = 'YES'
        //--   AND base.Delivery_Via = 'MOBILE'
        //--  THEN base.Incentive
        //--  ELSE 0
        //-- END AS Final_Incentive
        //base.Incentive AS Final_Incentive


        //FROM (
        //  -- First Subquery: cod_download
        //  SELECT
        //    'E-Commerce' AS Billing_Type,
        //    a.cn_number AS Cn_number,
        //    a.DELIVERY_DATE AS Delivery_Date,
        //    a.DELIVERY_TIME AS Delivery_Time,
        //    c.client_id AS Client_id,
        //    c.shipment_name AS Client_Name,
        //    a.ARVL_DEST AS Station_id,
        //    ci.ZONE_NAME AS Zone,
        //    ci.CITY_NAME AS Station,
        //    c.shipment_type_id AS Shipment_id,
        //    s.shipment_type AS Shipment_type,
        //    c.booked_packet_no_piece AS No_of_peices,
        //    c.booked_packet_weight AS Weight,
        //    a.COURIER_ID AS Cour_id,
        //    a.Cour_Name AS Cour_Name,
        //    a.STATUS AS STATUS,
        //    a.RECEIVER_NAME AS Receiver_Name,
        //    a.REASON AS Reason,

        //    hr_rc.EMP_NO AS Emp_No,
        //     hr_ep.name AS Emp_Name,
        //     hr_ep.APPOINT_DATE AS APPOINT_DATE,
        //     hr_ep.LEFT_DATE AS LEFT_DATE,
        //     hr_cc.name AS CodeType,    

        //    a.cnic_no AS Cnic_No,
        //    a.ARVL_VIA AS Arvl_Via,
        //cv.RateID,
        //    -- cv.Category_Name_in_Policy AS Category,
        //    cv.Category AS Category,

        //    CASE
        //      WHEN a.cnic_no IN ( '0000000000000','1111111111111','9999999999999') THEN 'NO'
        //      WHEN LENGTH(TRIM(a.cnic_no)) = 13 AND a.cnic_no REGEXP '^[0-9]+$' THEN 'YES'
        //      ELSE 'NO'
        //    END AS Cnic_delivery,
        //    CASE 
        //      WHEN a.ARVL_VIA IN ('API', 'LMD') THEN 'MOBILE'
        //      ELSE 'Manual'
        //    END AS Delivery_Via,
        //    cv.Incentive
        //  FROM
        //    test.arival_dv_july_aug a
        //    INNER JOIN lcs_db.cod_download c ON a.cn_number = c.CN_NUMBER
        //    INNER JOIN lcs.city ci ON c.dest_city_id = ci.CITY_ID

        //    INNER JOIN lcs_hr.hr_locationmapping lm ON a.ARVL_DEST=lm.BStationId
        //    INNER JOIN lcs_setup.locations l ON lm.GlLocationId=l.LocationID AND l.IsDeleted=0
        //    INNER JOIN lcs_hr.hr_city hr_c ON l.CityID=hr_c.station_id 

        //    INNER JOIN lcs_billing.shipment_codes s ON c.shipment_type_id = s.shipment_code_id
        //    INNER JOIN lcs_db.client_vas cv ON c.client_id = cv.CLNT_ID

        //--    INNER JOIN lcs_hr.hr_city hr_c ON a.ARVL_DEST = hr_c.Station_Id
        //       LEFT JOIN lcs_hr.hr_employeeroutecode hr_rc ON a.COURIER_ID = hr_rc.routecode AND hr_c.code = hr_rc.citycode   AND hr_rc.todate IS NULL    
        //       LEFT JOIN lcs_hr.couriercodetype hr_cc ON hr_rc.CodeType = hr_cc.id AND hr_cc.Id NOT IN (4,3,10,11)
        //       LEFT JOIN test.hr_employeepersonaldetail hr_ep ON hr_rc.Emp_No =  hr_ep.Emp_No
        //  WHERE
        //     a.DELIVERY_DATE BETWEEN @todate AND @fromdate
        //    AND a.ARVL_DEST = '{stationid}'
        //    -- AND a.COURIER_ID IN '00990'
        //    -- AND cv.category = 'E-Commerce Zero COD'
        //    AND a.STATUS = 'DV'
        //    -- AND c.client_id IN (049676, 545237, 545238, 567515, 021298, 021314, 554908)

        //  UNION ALL

        //  -- Second Subquery: billing_details
        //  SELECT
        //    b.Billing_Type,
        //    a.cn_number AS Cn_number,
        //    a.DELIVERY_DATE AS Delivery_Date,
        //    a.DELIVERY_TIME AS Delivery_Time,
        //    b.client_id,

        //--    c.CLNT_NAME AS Client_Name,
        //  cv.CLNT_NAME AS   Client_Name,
        //    a.ARVL_DEST AS Station_id,
        //    ci.ZONE_NAME AS Zone,
        //    ci.CITY_NAME AS Station,
        //    b.shipment_type_id AS Shipment_id,
        //    s.shipment_type AS Shipment_type,
        //    b.no_of_peices AS No_of_peices,
        //    b.weight AS Weight,
        //    a.COURIER_ID AS Cour_id,
        //    a.Cour_Name AS Cour_Name,
        //    a.STATUS AS STATUS,
        //    a.RECEIVER_NAME AS Receiver_Name,
        //    a.REASON AS Reason,

        //    hr_rc.EMP_NO AS Emp_No,
        //     hr_ep.name AS Emp_Name,
        //     hr_ep.APPOINT_DATE AS APPOINT_DATE,
        //     hr_ep.LEFT_DATE AS LEFT_DATE,
        //     hr_cc.name AS CodeType,     

        //    a.cnic_no AS Cnic_No,
        //    a.ARVL_VIA AS Arvl_Via,
        //cv.RateID,
        //    -- cv.Category_Name_in_Policy AS Category,
        //    cv.Category AS Category,
        //    CASE 
        //      WHEN a.cnic_no IN ( '0000000000000','1111111111111','9999999999999') THEN 'NO'
        //      WHEN LENGTH(TRIM(a.cnic_no)) = 13 AND a.cnic_no REGEXP '^[0-9]+$' THEN 'YES'
        //      ELSE 'NO'
        //    END AS Cnic_delivery,
        //    CASE 
        //      WHEN a.ARVL_VIA IN ('API', 'LMD') THEN 'MOBILE' 
        //      ELSE 'Manual'
        //    END AS Delivery_Via,
        //    cv.Incentive
        //  FROM
        //    test.arival_dv_july_aug a
        //    INNER JOIN lcs_billing_download.billing_details b ON a.cn_number = b.CN_NUMBER AND b.is_deleted=0
        //    -- for MIS7
        //--    INNER JOIN lcs_billing_download.client c ON b.client_id = c.CLNT_ID AND b.station_id = c.City_id
        //    -- for central 
        //    INNER JOIN lcs_billing.client c ON b.client_id = c.CLNT_ID AND b.station_id = c.City_id

        //    INNER JOIN lcs_billing.shipment_codes s ON b.shipment_type_id = s.shipment_code_id
        //    INNER JOIN lcs.city ci ON a.ARVL_DEST = ci.CITY_ID
        //    INNER JOIN lcs_hr.hr_locationmapping lm ON a.ARVL_DEST=lm.BStationId
        //    INNER JOIN lcs_setup.locations l ON lm.GlLocationId=l.LocationID AND l.IsDeleted=0
        //    INNER JOIN lcs_hr.hr_city hr_c ON l.CityID=hr_c.station_id 


        //    INNER JOIN lcs_db.client_vas cv ON b.client_id = cv.CLNT_ID  AND b.Station_id = cv.City_id

        //--     INNER JOIN lcs_hr.hr_city hr_c ON a.ARVL_DEST = hr_c.Station_Id
        //    LEFT JOIN lcs_hr.hr_employeeroutecode hr_rc ON a.COURIER_ID = hr_rc.routecode AND hr_c.code = hr_rc.citycode  AND hr_rc.todate IS NULL
        //    LEFT JOIN lcs_hr.couriercodetype hr_cc ON hr_rc.CodeType = hr_cc.id AND hr_cc.Id NOT IN (4,3,10,11)
        //    LEFT JOIN test.hr_employeepersonaldetail hr_ep ON hr_rc.Emp_No =  hr_ep.Emp_No

        //  WHERE
        //     a.DELIVERY_DATE BETWEEN @todate AND @fromdate
        //    AND a.ARVL_DEST = '{stationid}'
        //    --     AND a.COURIER_ID IN '00990'
        //   --  AND a.COURIER_ID = '00006'
        //    -- AND cv.category NOT IN ('E-Commerce Zero COD')
        //    AND a.STATUS = 'dv'
        //    /*
        //     AND b.client_id IN (
        //      000443,000620,001350,002178,002540,004371,004372,004373,004969,
        //      009677,009927,009961,018061,018261,018628,019954,020044,021210,
        //      044207,045157,045173,046013,046045,046214,046236,046463,046466,
        //      046470,046561,046568,046946,046947,046948,047234,047553,047554,
        //      047560,048299,048751,049077,049083,049084,049089,049098,049499,
        //      049576,049577,049599,070632,070633,080623,087162,090435,090608,
        //      090813,888751,888789
        //    )
        //    */
        //) base

        //GROUP BY base.Cn_number;";

        List<VasConsimentsModel> vasConsimentData = new List<VasConsimentsModel>();

        //List<int> stationIds = new List<int>{ 11667, 12986, 12987, 6363 };

        string stationCsv = string.Join(",", stationid);


        using (var con = new MySqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["Central_OPS"].ConnectionString))
        {
            await con.OpenAsync();
            //var vasConsimentData = await con.QueryAsync<VasConsimentsModel>(GetDataquery, new { @todate = todate, @fromdate = fromdate }, commandTimeout: int.MaxValue);

            vasConsimentData = con.Query<VasConsimentsModel>("CALL lcs_db.GetVasShipments_Staging(@Todate, @Fromdate,@Stationid)",
                                                                                new { Todate = @todate, Fromdate = @fromdate, Stationid = stationCsv },
                                                                                 commandTimeout: int.MaxValue).ToList();

            await con.CloseAsync();
            return vasConsimentData.GroupBy(x => x.Cn_number).Select(y => y.First()).ToList();
        }


    }

    MySqlTransaction trans;

    //OLd Method
    //private async Task<int> DataEntry(List<CashConsimentsModel> dt, MySqlConnection con)
    //{

    //    int noOfRowsDeleted = 0;
    //    //var ddt = dt.Where(x => x.cn_number == "UE602195399").FirstOrDefault();
    //    //dt.Remove(ddt);

    //    try
    //    {
    //        //var dlt = await con.BeginTransactionAsync();

    //        //    await con.ExecuteAsync(@"DELETE FROM `lcs_hr`.`hr_cash_consignments` WHERE  `Station_id` = @city AND billing_date   BETWEEN @todate AND @fromdate ;",
    //        //    new { @todate = todate, @fromdate = fromdate, @city = stationid }, transaction: dlt, commandTimeout: int.MaxValue);

    //        //dlt.Commit();
    //        //await con.CloseAsync();


    //        DAL.ExecuteNonQuery(con, CommandType.Text, $@"DELETE FROM `lcs_hr`.`hr_cash_consignments` WHERE   LPAD(Station_id,5,'0') = '{stationid}' AND billing_date   BETWEEN '{todate.ToString("yyyy-MM-dd")}' AND '{fromdate.ToString("yyyy-MM-dd")}' ;");

    //        trans = await con.BeginTransactionAsync();

    //        string query = @"INSERT INTO lcs_hr.hr_cash_consignments (
    //                cn_number,
    //                Station_id,
    //                billing_date,
    //                no_of_peices,
    //                weight,
    //                rate,
    //                Net_Amt,
    //                dec_value,
    //                Insurance_Rate,
    //                Insurance_Premium_Amt,
    //                amount,
    //                Insurance_Comm,
    //                Shipment_id,
    //                Shipment,
    //                dest_City_id,
    //                Overnight_Zone,
    //                Overland_Zone,
    //                cour_id,
    //                EconomyCommission,
    //                OverlandCommission,
    //                OvernightDoxCom,
    //                ShipmentType,
    //                FlyerCommision,
    //                AllInOneCom,
    //                DocCareCom,
    //                MofaCom,
    //                IntDoxCom,
    //                IntParcelCom,
    //                IntEconomyCom,
    //                LeopdBoxCZ1KG,
    //                LeopdBoxCZ2KG,
    //                LeopdBoxCZ5KG,
    //                LeopdBoxCZ10KG,
    //                LeopdBoxCZ15KG,
    //                LeopdBoxCZ25KG,
    //                RetailCOD,
    //                GiftWiftCom,
    //                MTDCom,
    //                CreatedDate
    //            )
    //            SELECT
    //                @cn_number,
    //                @Station_id,
    //                @billing_date,
    //                @no_of_peices,
    //                @weight,
    //                @rate,
    //                @Net_Amt,
    //                @dec_value,
    //                @Insurance_Rate,
    //                @Insurance_Premium_Amt,
    //                @amount,
    //                @Insurance_Comm,
    //                @Shipment_id,
    //                @Shipment,
    //                @dest_City_id,
    //                @Overnight_Zone,
    //                @Overland_Zone,
    //                @cour_id,
    //                @EconomyCommission,
    //                @OverlandCommission,
    //                @OvernightDoxCom,
    //                @ShipmentType,
    //                @FlyerCommision,
    //                @AllInOneCom,
    //                @DocCareCom,
    //                @MofaCom,
    //                @IntDoxCom,
    //                @IntParcelCom,
    //                @IntEconomyCom,
    //                @LeopdBoxCZ1KG,
    //                @LeopdBoxCZ2KG,
    //                @LeopdBoxCZ5KG,
    //                @LeopdBoxCZ10KG,
    //                @LeopdBoxCZ15KG,
    //                @LeopdBoxCZ25KG,
    //                @RetailCOD,
    //                @GiftWiftCom,
    //                @MTDCom,
    //                @CreatedDate
    //            WHERE NOT EXISTS(SELECT 1 FROM lcs_hr.hr_cash_consignments WHERE cn_number = @cn_number);";

    //        //string query = @"INSERT INTO `lcs_hr`.`hr_cash_consignments` (
    //        //             cn_number,
    //        //            Station_id,
    //        //            billing_date,
    //        //            no_of_peices,
    //        //            weight,
    //        //            rate,
    //        //            Net_Amt,
    //        //            dec_value,
    //        //            Insurance_Rate,
    //        //            Insurance_Premium_Amt,
    //        //            amount,
    //        //            Insurance_Comm,
    //        //            Shipment_id,
    //        //            Shipment,
    //        //            dest_City_id,
    //        //            Overnight_Zone,
    //        //            Overland_Zone,
    //        //            cour_id,
    //        //            CreatedDate
    //        //            )
    //        //            VALUES
    //        //              (
    //        //                @cn_number,
    //        //                @Station_id,
    //        //                @billing_date,
    //        //                @no_of_peices,
    //        //                @weight,
    //        //                @rate,
    //        //                @Net_Amt,
    //        //                @dec_value,
    //        //                @Insurance_Rate,
    //        //                @Insurance_Premium_Amt,
    //        //                @amount,
    //        //                @Insurance_Comm,
    //        //                @Shipment_id,
    //        //                @Shipment,
    //        //                @dest_City_id,
    //        //                @Overnight_Zone,
    //        //                @Overland_Zone,
    //        //                @cour_id,
    //        //                @CreatedDate
    //        //              );";

    //        // find any duplicate cn to resist to insert it again 


    //        // below query commit to close sync

    //        //string query = @"INSERT INTO `lcs_hr`.`hr_cash_consignments` (
    //        //             cn_number,
    //        //            Station_id,
    //        //            billing_date,
    //        //            no_of_peices,
    //        //            weight,
    //        //            rate,
    //        //            Net_Amt,
    //        //            dec_value,
    //        //            Insurance_Rate,
    //        //            Insurance_Premium_Amt,
    //        //            amount,
    //        //            Insurance_Comm,
    //        //            Shipment_id,
    //        //            Shipment,
    //        //            dest_City_id,
    //        //            Overnight_Zone,
    //        //            Overland_Zone,
    //        //            cour_id,
    //        //            CreatedDate
    //        //            )
    //        //            SELECT
    //        //                @cn_number,
    //        //                @Station_id,
    //        //                @billing_date,
    //        //                @no_of_peices,
    //        //                @weight,
    //        //                @rate,
    //        //                @Net_Amt,
    //        //                @dec_value,
    //        //                @Insurance_Rate,
    //        //                @Insurance_Premium_Amt,
    //        //                @amount,
    //        //                @Insurance_Comm,
    //        //                @Shipment_id,
    //        //                @Shipment,
    //        //                @dest_City_id,
    //        //                @Overnight_Zone,
    //        //                @Overland_Zone,
    //        //                @cour_id,
    //        //                @CreatedDate WHERE NOT EXISTS(SELECT 1 FROM `lcs_hr`.`hr_cash_consignments` WHERE CN_NUMBER = @cn_number);";


    //        //below query is comment

    //        //  string query = @"INSERT INTO `lcs_hr`.`hr_cash_consignments` (
    //        //               cn_number,
    //        //              Station_id,
    //        //              billing_date,
    //        //              no_of_peices,
    //        //              weight,
    //        //              rate,
    //        //              Net_Amt,
    //        //              dec_value,
    //        //              Insurance_Rate,
    //        //              Insurance_Premium_Amt,
    //        //              amount,
    //        //              Insurance_Comm,
    //        //              Shipment_id,
    //        //              Shipment,
    //        //              dest_City_id,
    //        //              Overnight_Zone,
    //        //              Overland_Zone,
    //        //              cour_id,
    //        //              CreatedDate
    //        //              )
    //        //              SELECT
    //        //                  @cn_number,
    //        //                  @Station_id,
    //        //                  @billing_date,
    //        //                  @no_of_peices,
    //        //                  @weight,
    //        //                  @rate,
    //        //                  @Net_Amt,
    //        //                  @dec_value,
    //        //                  @Insurance_Rate,
    //        //                  @Insurance_Premium_Amt,
    //        //                  @amount,
    //        //                  @Insurance_Comm,
    //        //                  @Shipment_id,
    //        //                  @Shipment,
    //        //                  @dest_City_id,
    //        //                  @Overnight_Zone,
    //        //                  @Overland_Zone,
    //        //                  @cour_id,
    //        //                  @CreatedDate WHERE NOT EXISTS(SELECT 1 FROM `lcs_hr`.`hr_cash_consignments` WHERE CN_NUMBER = @cn_number);";

    //        noOfRowsDeleted = 0;
    //        // var abc = dt.Where(x => x.Insurance_Rate.Length > 7);
    //        //  noOfRowsDeleted = await con.ExecuteAsync(query, dt, transaction: trans);
    //        noOfRowsDeleted = await con.ExecuteAsync(query, dt, transaction: trans, commandTimeout: int.MaxValue);

    //        trans.Commit();


    //        bool chk = chkBillingStatus.Checked ? true : false;

    //        string confirmationQuery = @"INSERT INTO `hr_acknowledgment` VALUES(1," + StateHelper.userid + ",Now()," + chk + ",NULL,NULL,NULL)";
    //        DAL.ExecuteNonQuery(con, CommandType.Text, confirmationQuery);

    //        await con.CloseAsync();


    //    }
    //    catch (MySqlException ex)
    //    {
    //        trans.Rollback();
    //        ErrorLogger.LogError(ex.InnerException);
    //        throw;
    //    }


    //    return noOfRowsDeleted;

    //}

    private async Task<int> DataEntry(List<CashConsimentsModel> dt, MySqlConnection con)
    {
        int noOfRowsInserted = 0;
        MySqlTransaction trans = await con.BeginTransactionAsync(); // Transaction is started asynchronously
        int batchSize = 500;
        DateTime currentDateTime = DateTime.Now; // Get the current DateTime

        try
        {
            // Delete existing data based on your conditions
            await con.ExecuteAsync(@"DELETE FROM `lcs_hr`.`hr_cash_consignments` WHERE `Station_id` IN @city AND billing_date BETWEEN @todate AND @fromdate;",
                new { @todate = todate, @fromdate = fromdate, @city = stationid }, transaction: trans, commandTimeout: int.MaxValue);

            // Prepare the insert query with the @CreatedDate parameter
            string query = @"REPLACE INTO `lcs_hr`.`hr_cash_consignments` (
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

    private async Task<int> VasDataEntry(List<VasConsimentsModel> dt, MySqlConnection con)
    {
        int noOfRowsInserted = 0;
        await con.OpenAsync();
        MySqlTransaction trans = await con.BeginTransactionAsync(); // Transaction is started asynchronously
        int batchSize = 500;
        DateTime currentDateTime = DateTime.Now; // Get the current DateTime

        try
        {
            // Delete existing data based on your conditions
            await con.ExecuteAsync(@"DELETE FROM `lcs_hr`.`hr_vas_incentive_detail` WHERE `Station_id` IN @city AND Delivery_Date BETWEEN @todate AND @fromdate;",
                new { @todate = todate, @fromdate = fromdate, @city = stationid }, transaction: trans, commandTimeout: int.MaxValue);

            // Prepare the insert query with the @CreatedDate parameter
            string query = @"REPLACE INTO `lcs_hr`.`hr_vas_incentive_detail` (
                        Billing_Type,
                        Cn_number,
                        Station_id,
                        Station,
                        Zone,
                        Delivery_Date,
                        Delivery_Time,
                        Client_id,
                        Client_Name,
                        Shipment_id,
                        Shipment_type,
                        No_of_peices,
                        Weight,
                        Cour_id,
                        Cour_Name,
                        Status,
                        Receiver_Name,
                        Reason,
Emp_No,
Emp_Name,
APPOINT_DATE,
LEFT_DATE,
CodeType,

                        Cnic_No,
                        Arvl_Via,
                        RateID,
                        Category,
                        Cnic_delivery,
                        Delivery_Via,
                        IncentivePayable,
                        IncentiveRate,
                        Final_Incentive,
                        CreatedDate
                      )
                      VALUES
                      (
                        @Billing_Type,
                        @Cn_number,
                        @Station_id,
                        @Station,
                        @Zone,
                        @Delivery_Date,
                        @Delivery_Time,
                        @Client_id,
                        @Client_Name,
                        @Shipment_id,
                        @Shipment_type,
                        @No_of_peices,
                        @Weight,
                        @Cour_id,
                        @Cour_Name,
                        @Status,
                        @Receiver_Name,
                        @Reason,

@Emp_No,
@Emp_Name,
@APPOINT_DATE,
@LEFT_DATE,
@CodeType,

                        @Cnic_No,
                        @Arvl_Via,
                        @RateID,
                        @Category,
                        @Cnic_delivery,
                        @Delivery_Via,
                        @IncentivePayable,
                        @IncentiveRate,
                        @Final_Incentive,
                        @CreatedDate
                      );";

            // Insert data in chunks of 1000 rows
            for (int i = 0; i < dt.Count; i += batchSize)
            {
                var chunk = dt.Skip(i).Take(batchSize).ToList();
                noOfRowsInserted += await con.ExecuteAsync(query, chunk.Select(item => new
                {
                    item.Billing_Type,
                    item.Cn_number,
                    item.Station_id,
                    item.Station,
                    item.Zone,
                    item.Delivery_Date,
                    item.Delivery_Time,
                    item.Client_id,
                    item.Client_Name,
                    item.Shipment_id,
                    item.Shipment_type,
                    item.No_of_peices,
                    item.Weight,
                    item.Cour_id,
                    item.Cour_Name,
                    item.Status,
                    item.Receiver_Name,
                    item.Reason,

                    item.Emp_No,
                    item.Emp_Name,
                    item.APPOINT_DATE,
                    item.LEFT_DATE,
                    item.CodeType,


                    item.Cnic_No,
                    item.Arvl_Via,
                    item.RateID,
                    item.Category,
                    item.Cnic_delivery,
                    item.Delivery_Via,
                    item.IncentivePayable,
                    item.IncentiveRate,
                    item.Final_Incentive,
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

    //protected void getZone()
    //{
    //    using (var con = DAL.GetConnection())
    //    {
    //        DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, string.Format(@"SELECT CODE, FullName  FROM `hr_regionalzones` WHERE CODE IN (SELECT `RZoneCode` FROM `hr_city` WHERE CODE IN  ({0}))", StateHelper.usercities));
    //        DataRow row = dt.NewRow();
    //        row[1] = "Please Select";
    //        row[0] = "00";
    //        dt.Rows.InsertAt(row, 0);
    //        ddlZone.DataTextField = "FullName";
    //        ddlZone.DataValueField = "CODE";
    //        ddlZone.DataSource = dt;
    //        ddlZone.DataBind();
    //        getCity();
    //    }
    //}

    //protected void getCity()
    //{
    //    using (var con = DAL.GetConnection())
    //    {
    //        DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, string.Format(@"SELECT Code, FullName  FROM hr_city c
    //                    INNER JOIN `lcs_user_location` ul ON ul.`city_code`=c.`Code`
    //                   where `RZoneCode`  =  {0} AND ul.`userid` = '{1}' ;", ddlZone.SelectedValue, StateHelper.userid));
    //        DataRow row = dt.NewRow();
    //        row[1] = "All";
    //        row[0] = "00";
    //        dt.Rows.InsertAt(row, 0);
    //        dropDownCity.DataTextField = "FullName";
    //        dropDownCity.DataValueField = "Code";
    //        dropDownCity.DataSource = dt;
    //        dropDownCity.DataBind();
    //    }
    //}

    protected void ddlZone_SelectedIndexChanged(object sender, EventArgs e)
    {
        getCity();
    }
}

//public class CashConsimentsModel
//{
//    public string cn_number  { get; set; }
//    public string Station_id   { get; set; }
//    public DateTime billing_date  { get; set; }
//    public int no_of_peices  { get; set; }
//    public decimal weight   { get; set; }
//    public decimal rate  { get; set; }
//    public decimal Net_Amt { get; set; }
//    public decimal dec_value { get; set; }
//    public string Insurance_Rate { get; set; }
//    public decimal Insurance_Premium_Amt { get; set; }
//    public decimal amount  { get; set; }
//    public decimal Insurance_Comm { get; set; }
//    public int shipment_id  { get; set; }
//    public string Shipment  { get; set; }
//    public string dest_City_id  { get; set; }
//    public string Overnight_Zone { get; set; }
//    public string Overland_Zone  { get; set; }
//    public string cour_id { get; set; }
//    public DateTime CreatedDate { get; set; }



//    public decimal EconomyCommission { get; set; }
//    public decimal OverlandCommission { get; set; }
//    public decimal OvernightDoxCom { get; set; }
//    public string ShipmentType { get; set; }
//    public decimal FlyerCommision { get; set; }
//    public decimal AllInOneCom { get; set; }
//    public decimal DocCareCom { get; set; }
//    public decimal MofaCom { get; set; }
//    public decimal IntDoxCom { get; set; }
//    public decimal IntParcelCom { get; set; }
//    public decimal IntEconomyCom { get; set; }
//    public decimal LeopdBoxCZ1KG { get; set; }
//    public decimal LeopdBoxCZ2KG { get; set; }
//    public decimal LeopdBoxCZ5KG { get; set; }
//    public decimal LeopdBoxCZ10KG { get; set; }
//    public decimal LeopdBoxCZ15KG { get; set; }
//    public decimal LeopdBoxCZ25KG { get; set; }
//    public decimal RetailCOD { get; set; }
//    public decimal GiftWiftCom { get; set; }
//    public decimal MTDCom { get; set; }


//}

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

public class VasConsimentsModel
{
    public string Billing_Type { get; set; }
    public string Cn_number { get; set; }
    public DateTime Delivery_Date { get; set; }
    public string Delivery_Time { get; set; }
    public string Client_id { get; set; }
    public string Client_Name { get; set; }
    public string Station_id { get; set; }
    public string Station { get; set; }
    public string Zone { get; set; }
    public string Shipment_id { get; set; }
    public string Shipment_type { get; set; }
    public int No_of_peices { get; set; }
    public decimal Weight { get; set; }
    public string Cour_id { get; set; }
    public string Cour_Name { get; set; }
    public string Status { get; set; }
    public string Receiver_Name { get; set; }
    public string Reason { get; set; }

    public string Emp_No { get; set; }
    public string Emp_Name { get; set; }
    public DateTime APPOINT_DATE { get; set; }
    public DateTime LEFT_DATE { get; set; }
    public string CodeType { get; set; }


    public string Cnic_No { get; set; }
    public string Arvl_Via { get; set; }
    public int RateID { get; set; }
    public string Category { get; set; }
    public string Cnic_delivery { get; set; }
    public string Delivery_Via { get; set; }
    public string IncentivePayable { get; set; }
    public int IncentiveRate { get; set; }
    public int Final_Incentive { get; set; }
    public DateTime CreatedDate { get; set; }

}
