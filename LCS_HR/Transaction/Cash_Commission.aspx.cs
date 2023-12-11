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
    string stationid = "";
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
        tmpstartdt = new DateTime(_year, _month , startday).AddMonths(monthDiff);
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
               // int resultCredit = 0;
                stationid = "";

                stationid = DAL.ExecuteScalar(con, CommandType.Text, "SELECT hc.station_id  FROM hr_city hc WHERE hc.Code=@citycode", new MySqlParameter("@citycode", dropDownCity.SelectedValue)).ToString();
              //  stationid = "00789,01236,01124,01238,01237,00083,00085,00084,00135,01135,00670,00790,04000,00790";
                if (string.IsNullOrEmpty(stationid))
                {
                    throw new ArgumentException("Station ID is not define for the selected city");
                }

                //_transaction = con.BeginTransaction();
                //DeleteRecords(con);
                List<CashConsimentsModel> listCash =  ProcessRecords().Result;
              //  DataTable dtCredit = ProcessRecordsCreditConsignments();
                result = DataEntry(listCash, con).Result;
                
             

                //  resultCredit = DataEntryCredit(dtCredit, con);
                //_transaction.Commit();
                message(result + " Record(s) inserted.", false);



            }
        }
        catch (ArgumentException ex)
        {

            message(ex.Message, true);
        }
        catch (MySqlException ex)
        {
           
            message("Database Error", true);

        }
        catch (Exception ex)
        {
           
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
    private async Task<List<CashConsimentsModel>>  ProcessRecords()
    {
        string GetDataquery = string.Empty;
        GetDataquery = $@"
SELECT DISTINCT * FROM (

SELECT a.cn_number, a.Station_id,a.billing_date,a.no_of_peices, a.weight, a.rate, 
(a.amount - (IFNULL(b.dec_value,0)*IFNULL(b.insurance_value,0))/100) AS Net_Amt,
IFNULL(b.dec_value,0) AS dec_value,
CONCAT (IFNULL(b.insurance_value,0),'%') Insurance_Rate,
(IFNULL(b.dec_value,0)*IFNULL(b.insurance_value,0))/100 AS Insurance_Premium_Amt,
a.amount, 
IFNULL((((IFNULL(b.dec_value,0)*IFNULL(b.insurance_value,0))/100) * 12/100),0) AS Insurance_Comm,
a.shipment_type_id AS shipment_id, sc.code Shipment
,a.dest_City_id,  zc.color_zone Overnight_Zone, c.OVERLAND_ZONE Overland_Zone, a.cour_id,NOW() AS CreatedDate 
FROM billing_details a 
LEFT JOIN shipment_codes sc ON a.shipment_type_id=sc.shipment_code_id 
LEFT JOIN lcs.city c ON a.dest_City_id = c.CITY_ID
LEFT JOIN zone_color zc ON zc.city_id = c.ZONE_ID 
LEFT JOIN lcs.booking_info b ON a.cn_number=b.CN_NUMBER AND b.is_deleted=0
WHERE 
a.Billing_Type = 'CASH' 
AND a.BILLING_DATE BETWEEN @todate AND @fromdate AND a.Amount != 0  AND a.is_deleted=0 
AND  a.station_id = '{stationid}'


UNION
SELECT a.cn_number, a.Station_id,a.billing_date,a.no_of_peices, a.weight, a.rate, 
(a.amount - (IFNULL(b.dec_value,0)*IFNULL(b.insurance_value,0))/100) AS Net_Amt,
IFNULL(b.dec_value,0) AS dec_value,
CONCAT (IFNULL(b.insurance_value,0),'%') Insurance_Rate,
(IFNULL(b.dec_value,0)*IFNULL(b.insurance_value,0))/100 AS Insurance_Premium_Amt,
a.amount, 
IFNULL((((IFNULL(b.dec_value,0)*IFNULL(b.insurance_value,0))/100) * 12/100),0) AS Insurance_Comm,
a.shipment_type_id AS shipment_id, sc.code Shipment
,a.dest_City_id,  zc.color_zone Overnight_Zone, c.OVERLAND_ZONE Overland_Zone, a.cour_id,NOW() AS CreatedDate 
FROM billing_details_hist a 
LEFT JOIN shipment_codes sc ON a.shipment_type_id=sc.shipment_code_id 
LEFT JOIN lcs.city c ON a.dest_City_id = c.CITY_ID
LEFT JOIN zone_color zc ON zc.city_id = c.ZONE_ID 
LEFT JOIN lcs.booking_info b ON a.cn_number=b.CN_NUMBER AND b.is_deleted=0
WHERE 
a.Billing_Type = 'CASH' 
AND a.BILLING_DATE BETWEEN @todate AND @fromdate AND a.Amount != 0  AND a.is_deleted=0 
AND  a.station_id = '{stationid}'
) AS xb 

UNION

SELECT 
a.CN_NUMBER,
a.origin_id,
a.Book_date,
a.pcs,
a.weight,
a.Rate,
a.leopard_total_Charges-a.Ins_Amount AS Net_Amt,
a.dec_value,
CONCAT (ROUND((a.Ins_Amount/a.dec_value)*100,2),'%') AS Insurance_Rate,

a.Ins_Amount AS Insurance_Premium_Amt,
a.leopard_total_Charges,
(a.Ins_Amount * 12 / 100) AS Insurance_Comm,
99 AS shipment_id,
CASE WHEN a.shipment_type = 'OVERNIGHT' THEN 'O' WHEN a.shipment_type = 'DETAIN' THEN 'V' ELSE '' END AS Shipment,
LPAD(a.dest_id, 5, 0) dest_id,
'' AS 'Overnight_Zone',
'' AS 'Overland_Zone',
LPAD(a.cour_id, 5, 0) AS cour_id,
  a.activity
  FROM lcs.rms_cod_booking a
WHERE a.origin_id='{stationid}'
AND a.is_deleted=0
AND a.status <> 'CL'
AND A.Book_date BETWEEN  @todate AND @fromdate ;";

        using (var con = new MySqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["LHR_Billing"].ConnectionString))
        {
           await con.OpenAsync();
          var cashConsimentData = await con.QueryAsync<CashConsimentsModel>(GetDataquery, new { @todate = todate, @fromdate = fromdate }, commandTimeout: int.MaxValue);
            
              await con.CloseAsync();
            return cashConsimentData.GroupBy(x => x.cn_number).Select(y => y.First()).ToList();
        }


    }
    MySqlTransaction trans;
    private async Task<int> DataEntry(List<CashConsimentsModel> dt, MySqlConnection con)
    {
        
        int noOfRowsDeleted = 0;
        
         
        
        try
        {
            //var dlt = await con.BeginTransactionAsync();
                
            //    await con.ExecuteAsync(@"DELETE FROM `lcs_hr`.`hr_cash_consignments` WHERE  `Station_id` = @city AND billing_date   BETWEEN @todate AND @fromdate ;",
            //    new { @todate = todate, @fromdate = fromdate, @city = stationid }, transaction: dlt, commandTimeout: int.MaxValue);

            //dlt.Commit();
            //await con.CloseAsync();


            DAL.ExecuteNonQuery(con, CommandType.Text, $@"DELETE FROM `lcs_hr`.`hr_cash_consignments` WHERE   LPAD(Station_id,5,'0') = '{stationid}' AND billing_date   BETWEEN '{todate.ToString("yyyy-MM-dd")}' AND '{fromdate.ToString("yyyy-MM-dd")}' ;");

            trans = await con.BeginTransactionAsync();
            string  query = @"INSERT INTO `lcs_hr`.`hr_cash_consignments` (
                         cn_number,
                        Station_id,
                        billing_date,
                        no_of_peices,
                        weight,
                        rate,
                        Net_Amt,
                        dec_value,
                        Insurance_Rate,
                        Insurance_Premium_Amt,
                        amount,
                        Insurance_Comm,
                        Shipment_id,
                        Shipment,
                        dest_City_id,
                        Overnight_Zone,
                        Overland_Zone,
                        cour_id,
                        CreatedDate
                        )
                        VALUES
                          (
                            @cn_number,
                            @Station_id,
                            @billing_date,
                            @no_of_peices,
                            @weight,
                            @rate,
                            @Net_Amt,
                            @dec_value,
                            @Insurance_Rate,
                            @Insurance_Premium_Amt,
                            @amount,
                            @Insurance_Comm,
                            @Shipment_id,
                            @Shipment,
                            @dest_City_id,
                            @Overnight_Zone,
                            @Overland_Zone,
                            @cour_id,
                            @CreatedDate
                          );";
            noOfRowsDeleted = 0;
            noOfRowsDeleted = await con.ExecuteAsync(query, dt, transaction: trans);

            trans.Commit();
          
            bool chk = chkBillingStatus.Checked ? true : false;

            string confirmationQuery = @"INSERT INTO `hr_acknowledgment` VALUES(1," + StateHelper.userid + ",Now()," + chk + ",NULL,NULL,NULL)";
            DAL.ExecuteNonQuery(con, CommandType.Text, confirmationQuery);

            await con.CloseAsync();


        }
        catch (MySqlException ex)
        {
            trans.Rollback();
            ErrorLogger.LogError(ex);
            throw;
        }


        return noOfRowsDeleted;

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

public class CashConsimentsModel
{
    public string cn_number  { get; set; }
    public string Station_id   { get; set; }
    public DateTime billing_date  { get; set; }
    public int no_of_peices  { get; set; }
    public decimal weight   { get; set; }
    public decimal rate  { get; set; }
    public decimal Net_Amt { get; set; }
    public decimal dec_value { get; set; }
    public string Insurance_Rate { get; set; }
    public decimal Insurance_Premium_Amt { get; set; }
    public decimal amount  { get; set; }
    public decimal Insurance_Comm { get; set; }
    public int shipment_id  { get; set; }
    public string Shipment  { get; set; }
    public string dest_City_id  { get; set; }
    public string Overnight_Zone { get; set; }
    public string Overland_Zone  { get; set; }
    public string cour_id { get; set; }
    public DateTime CreatedDate { get; set; }

}