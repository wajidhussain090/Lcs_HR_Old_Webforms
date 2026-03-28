using Dapper;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Transaction_TagCommission : System.Web.UI.Page
{
    string page_id = "";

    string stationsIDSFrom = string.Empty;
   string stationIDTo = string.Empty;
    string locationIDFrom = string.Empty;
    string locationIDTo = string.Empty;
    int month = 0;
    int year = 0;
    DataTable dt_rates = new DataTable();
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Tag Commission";
        DataRow dr = LCS.checkrights("003", "003", "015");
        page_id = "003003015";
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
    protected void btnProcess_Click(object sender, EventArgs e)
    {
       // MySqlTransaction _transaction = null;
        try
        {
            string fromcityID = ddlCityFrom.SelectedValue.ToString();
            string tocityID = ddlToCity.SelectedValue.ToString();
             month = Convert.ToInt32(ddlMonth.SelectedValue);
             year = Convert.ToInt32(ddlYear.SelectedValue);
            string[] routeIDs = txtRouteCodes.Text.TrimEnd().Split(',');
            string fRouteIds = string.Empty;

            for (int i = 0; i < routeIDs.Length; i++)
            {
                fRouteIds += "'"+routeIDs[i].Trim().PadLeft(5, '0')+ "'" + ",";
            }
            if (!string.IsNullOrEmpty(fRouteIds))
            {
                fRouteIds = fRouteIds.TrimEnd(',');
            }

            using (var con = DAL.GetConnection())
            {

                var rs = con.QueryAsync<string>(@"SELECT DISTINCT `BStationId` FROM lcs_hr.`hr_locationmapping` lm 
WHERE lm.GlLocationId IN(SELECT l.LocationID FROM lcs_setup.locations l
WHERE l.BILLINGCITYID = (SELECT c.station_id FROM lcs_hr.hr_city c WHERE c.Code = @citycode)) AND BStationId IS NOT NULL;", new { @citycode = ddlCityFrom.SelectedValue.ToString() }, commandTimeout: int.MaxValue).Result;

               
                stationIDTo = DAL.ExecuteScalar(con, CommandType.Text, "SELECT hc.station_id  FROM hr_city hc WHERE hc.Code=@citycode", new MySqlParameter("@citycode", ddlToCity.SelectedValue)).ToString();
                if (rs.Count() == 0)
                {
                    stationsIDSFrom = DAL.ExecuteScalar(con, CommandType.Text, "SELECT hc.station_id  FROM hr_city hc WHERE hc.Code=@citycode", new MySqlParameter("@citycode", ddlCityFrom.SelectedValue)).ToString();
                }
                else
                {
                    foreach (var item in rs.ToList())
                    {

                        stationsIDSFrom += "'" + item.ToString() + "'" + ",";
                    }
                }
             


                var loc = con.QueryAsync<string>($@"SELECT DISTINCT `GlLocationId` FROM lcs_hr.`hr_locationmapping` WHERE
                  BStationId IN ({stationsIDSFrom.TrimEnd(',')});", commandTimeout: int.MaxValue).Result;

                foreach (var item in loc.ToList())
                {
                    locationIDFrom += item.ToString() + ",";
                }
                if (string.IsNullOrEmpty(locationIDFrom))
                {
                    throw new ArgumentException("Location ID is not define for the selected city");
                }
                else
                {
                    locationIDFrom = locationIDFrom.TrimEnd(',');
                }

                var locTo = con.QueryAsync<string>($@"SELECT DISTINCT `GlLocationId` FROM lcs_hr.`hr_locationmapping` WHERE
                  BStationId IN ({stationIDTo.TrimEnd(',')});", commandTimeout: int.MaxValue).Result;

                foreach (var item in locTo.ToList())
                {
                    locationIDTo += item.ToString() + ",";
                }
                if (string.IsNullOrEmpty(locationIDTo))
                {
                    throw new ArgumentException("Location ID is not define for the selected city");
                }
                else
                {
                    locationIDTo = locationIDTo.TrimEnd(',');
                }


                string checkQuery = $@"SELECT * FROM `hr_olecommission` WHERE commonth = {month} AND comyear = {year} AND StationID IN ({stationsIDSFrom.TrimEnd(',')})
                AND CourierID IN ({fRouteIds})";


                DataTable dtRecordExist = DAL.ExecuteDataTable(con, CommandType.Text, checkQuery);
                if (dtRecordExist!=null && dtRecordExist.Rows.Count>0)
                {
                   
                   // _transaction = con.BeginTransaction();

                    string updatequery = $@"Update hr_olecommission Set StationId = '{stationIDTo}' Where commonth = {month} AND comyear = {year} AND StationID IN ({stationsIDSFrom.TrimEnd(',')})
                    AND CourierID IN ({fRouteIds})";

                  int rowsaffected =   DAL.ExecuteNonQuery(con, CommandType.Text, updatequery);
                    if (rowsaffected>0)
                    {
                      string  Delquery = $"DELETE FROM `hr_olecommissionprocess` WHERE YEAR = @year AND MONTH = @month AND FIND_IN_SET( `GlLocationId`,@LocIDs) AND CourierID IN ({fRouteIds})  ;";
                        DAL.ExecuteNonQuery(con, CommandType.Text, Delquery, new MySqlParameter("@month", Convert.ToInt32(ddlMonth.SelectedValue)), new MySqlParameter("@year", Convert.ToInt32(ddlYear.SelectedValue)), new MySqlParameter("@LocIDs", locationIDFrom));
                       // _transaction.Commit();
                        dt_rates = DAL.ExecuteDataTable(con, CommandType.Text, "SELECT RateID,`Type`,`RateType`,Rate FROM hr_commissionpolicy  WHERE  `RateID` BETWEEN 1 AND 12;");
                        if (dt_rates == null || dt_rates.Rows.Count == 0)
                        {
                            throw new ArgumentException("Commission Rates not defined.");
                        }
                        // CalculateCommissionOPS_Staff().Wait();
                        CalculateCommissionOLE_Leopards().Wait();
                        //  CalculateCommissionExpressBookingCredit().Wait();
                        CalculateCommissionRBICredit().Wait();
                        CalculateCommissionExpressBookingCreditProject().Wait();
                        CalculateCommissionDeliveryCredit().Wait();
                        message("Commission Taging Process Execute Successfully!", false);
                    }

                }
                else
                {
                    message("No Record Found for Tagging!", true);
                }

            }
        }
        catch (ArgumentException ex)
        {


            message(ex.Message, true);
        }
        catch (MySqlException ex)
        {
           
            ErrorLogger.LogError(ex);
            message(ex.Message.ToString(), true);

        }
        catch (Exception ex)
        {

            ErrorLogger.LogError(ex);
            message(ex.Message.ToString(), true);

        }

    }

    protected void btnreset_Click(object sender, EventArgs e)
    {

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
        btnProcess.Enabled = StateHelper.user_role == "021" ? false : true;
    }

    private void GetData()
    {
        LCS.BindYearDropDown(ddlYear);
        LCS.BindMonthDropDown(ddlMonth, StateHelper.workingdate.Month);
        BindCityCombo();

    }
    private void BindCityCombo()
    {

        using (var _connection = DAL.GetConnection())
        {
            var cities = LCS.GetCities(_connection, "001", StateHelper.userid, true);
            if (cities != null)
            {
                ddlCityFrom.DataTextField = "FullName";
                ddlCityFrom.DataValueField = "Code";
                ddlCityFrom.DataSource = cities;
                ddlCityFrom.DataBind();

                ddlToCity.DataTextField = "FullName";
                ddlToCity.DataValueField = "Code";
                ddlToCity.DataSource = cities;
                ddlToCity.DataBind();
            }
        }
    }


//    private async Task<bool> CalculateCommissionOPS_Staff()
//    {
//        /*Calculate And Save Commission 2,3,4 RateID*/
//        var con = new MySqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["connectionstring"].ConnectionString);
//        await con.OpenAsync();

//        var TotalWeightStationWise = con.QueryAsync<TotalWeightLocationWise>(@"SELECT lm1.GlLocationId,l.LocationName,SUM(com.No_Of_Shipment) AS No_Of_Shipment
//,SUM(com.No_Of_Pieces) AS No_Of_Pieces,SUM(com.Total_Weight) AS Total_Weight,com.RateID
// FROM lcs_hr.hr_olecommission com
// INNER JOIN hr_locationMapping lm1 ON com.StationId=lm1.BStationId
// INNER JOIN lcs_setup.locations l ON lm1.GlLocationId=l.LocationID
// WHERE `ComYear` = @year AND `ComMonth` = @month AND `StationId` IN  @station
// AND `RateID`  IN (2,3,4) GROUP BY lm1.GlLocationId, RateID ORDER BY RateID ASC ;", new { @year = year, @month = month, @station = stationIDTo }, commandTimeout: int.MaxValue).Result;

//        await con.CloseAsync();
//        if (TotalWeightStationWise.ToList().Count > 0)
//        {
//            List<OLECommissionPerKG> dtList = new List<OLECommissionPerKG>();
//            foreach (var item in TotalWeightStationWise.ToList())
//            {
//                var rateObj = dt_rates.AsEnumerable().FirstOrDefault(x => x.Field<int>("RateID") == item.RateID);
//                if (rateObj != null)
//                {
//                    OLECommissionPerKG objPerKG = new OLECommissionPerKG();
//                    int glLocID = item.GlLocationId;
//                    int rateID = item.RateID;
//                    var totalweight = item.Total_Weight;
//                    var rate = rateObj.Field<decimal>("Rate");
//                    var finalAmt = totalweight * rate;
//                    objPerKG.GlLocationId = glLocID;
//                    objPerKG.RateID = rateID;
//                    objPerKG.oleCommission = finalAmt;

//                    dtList.Add(objPerKG);
//                }
//            }

//            bool result = await SaveOLECommissionAfterProcess(dtList, "2,3,4", true);
//            return result;
//        }
//        else
//        {
//            return false;
//        }






//    }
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
                  WHERE  a.`ComMonth`=@month AND a.`ComYear`= @year  AND ifnull(r.CodeType,0) <> 3
                 AND r.citycode IN (@cityId) AND RateID = 5
                 GROUP BY a.StationId,a.CourierId,a.`RateID` 
                 ORDER BY RateID;", new { @year = year, @month = month, @cityId = ddlToCity.SelectedValue.ToString() }, commandTimeout: int.MaxValue).Result;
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
                        WHERE a.`ComMonth`= @month AND a.`ComYear`= @year AND ifnull(c.CodeType,0) <> 3 AND b.`Code`= @cityId AND a.`RateID` = 1
                        GROUP BY a.StationId,a.CourierId,a.`RateID`;", new { @year = year, @month = month, @cityId = ddlToCity.SelectedValue.ToString() }, commandTimeout: int.MaxValue).Result;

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
    private async Task<bool> CalculateCommissionExpressBookingCredit()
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
                        WHERE a.`ComMonth`= @month AND a.`ComYear`= @year AND ifnull(c.CodeType,0) Not IN (3,9) AND b.`Code`= @cityId AND a.`RateID` IN(6,7,8)
                        GROUP BY a.StationId,a.CourierId,a.`RateID`;", new { @year = year, @month = month, @cityId = ddlToCity.SelectedValue.ToString() }, commandTimeout: int.MaxValue).Result;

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

            bool result = await SaveOLECommissionAfterProcess(dtList, "6,7,8", true);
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
                        WHERE a.`ComMonth`= @month AND a.`ComYear`= @year AND ifnull(c.CodeType,0) IN (9) AND b.`Code`= @cityId AND a.`RateID` IN(6,7,8)
                        GROUP BY a.StationId,a.CourierId,a.`RateID`;", new { @year = year, @month = month, @cityId = ddlToCity.SelectedValue.ToString() }, commandTimeout: int.MaxValue).Result;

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
                var finalAmt = totalShipments * rate;
                objPerKG.GlLocationId = glLocID;
                objPerKG.RateID = rateID;
                objPerKG.oleCommission = finalAmt;
                objPerKG.CourierID = item.CourierID;
                cour_ids.Add(item.CourierID);

                dtList.Add(objPerKG);
            }


            await con.ExecuteAsync(" DELETE FROM `hr_olecommissionprocess` WHERE `Year` = " + year + " AND `Month` =" + month + " AND GlLocationId IN (" + locationIDTo + ")  AND CourierID IN @courID  AND FIND_IN_SET( `RateId`,'6,7,8');", new { @courID = cour_ids });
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
 WHERE  a.`ComMonth`=@month AND a.`ComYear`= @year  AND IFNULL(r.CodeType,0) <> 3
AND r.citycode IN (@cityId) AND RateID IN (11,12) 
GROUP BY a.StationId,a.CourierId,a.`RateID` 
ORDER BY RateID;
;", new { @year = year, @month = month, @cityId = ddlToCity.SelectedValue.ToString() }, commandTimeout: int.MaxValue).Result;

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
        await con.OpenAsync();


        var query = @"SELECT 
e.`LocationId` AS `GlLocationId`,
a.`Cour_Id` AS `CourierId`,
a.`RateID` AS `RateID`,
CASE WHEN c.RBIExclude=b'1' THEN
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
                        WHERE a.`Month`= @month AND a.`Year`= @year AND ifnull(c.CodeType,0) Not IN (3,9) 
AND b.`Code`= @cityId
AND a.`RateID` IN(75,76,77,78)
GROUP BY a.Station_id,a.Cour_Id,a.`RateID`;";
        var objRbiIncetive = await con.QueryAsync<OLECommissionPerKG>(query, new { @year = year, @month = month, @cityId = ddlToCity.SelectedValue.ToString() }, commandTimeout: int.MaxValue);


        await con.CloseAsync();
        if (objRbiIncetive.ToList().Count > 0)
        {
            bool result = await SaveOLECommissionAfterProcess(objRbiIncetive.ToList(), "75,76,77,78", true);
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
        await con.OpenAsync();
        var trans = await con.BeginTransactionAsync();
        //string query = @"delete from hr_cash_consignments where Station_id=@citycode";
        //DAL.ExecuteNonQuery(con, CommandType.Text, query, new MySqlParameter("@month", _month), new MySqlParameter("@year", _year), new MySqlParameter("@citycode", stationid.Trim()));


        try
        {

            if (delete)
            {
                await con.ExecuteAsync(" DELETE FROM `hr_olecommissionprocess` WHERE `Year` = " + year + " AND `Month` =" + month + " AND GlLocationId IN (" + locationIDTo + ")  AND FIND_IN_SET( `RateId`,'" + rateID + "');", transaction: trans);
            }

            string query = string.Empty;

            query = string.Format(@"
  INSERT INTO `lcs_hr`.`hr_olecommissionprocess` VALUES(@year, @month, @glLOCID,@courierId,@ratedID,@TotalAmt, @createdBy ,@createdDate)"
);
            await con.ExecuteAsync(query, objOleComm.Select(x => new
            {
                @year = year,
                @month = month,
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

 class CommissionPolicy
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

 class TotalWeightLocationWise
{
    public int GlLocationId { get; set; }
    public string LocationName { get; set; }
    public decimal Total_Weight { get; set; }
    public int No_Of_Shipment { get; set; }
    public int No_Of_Pieces { get; set; }
    public int RateID { get; set; }
    public string CourierID { get; set; }
}