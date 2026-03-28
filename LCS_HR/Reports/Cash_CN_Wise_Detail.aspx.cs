using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Web.Services;
using AjaxControlToolkit;
using System.Text;
using Dapper;

public partial class Reports_Cash_CN_Wise_Detail : Page
{
    int Year;
    int Month;


    string page_id = "";

    List<string> stationsIDS = new List<string>();

    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Cash Monthly Commission Detail";
        DataRow dr = LCS.checkrights("004", "002", "024");
        //page_id = "004002009";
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
            btnUpload.Enabled = true;
        }
        //else
        //{
        //    btnupdate.Enabled = true;
        //    btndelete.Enabled = true;
        //}
    }

    #endregion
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
    }


    protected void btnsave_Click(object sender, EventArgs e)
    {
        try
        {

            string criteria = "''";

            var resultSet = GetCommission();

            if (ddlExport.SelectedValue != "1")
            {
                ReportsClass rptClass = new ReportsClass(
                resultSet,
                @"Rpts\Monthly_Commission_Detail.rpt",
                "Monthly Commission Detail of " + ddlMonth.SelectedItem.Text + ", " + ddlYear.SelectedValue,
                "Leopards Courier Service Pvt. Ltd",
                (Export)ddlExport.SelectedIndex,
                Response
                );
                criteria += (ddlCity.SelectedItem.Text.Trim()).ToNewLine();
                rptClass.Criteria = criteria;
                rptClass.PrintReport();

            }
            else
            {
                LCS.ExportToExcel(resultSet, Response, "Commission Detail", Context, "", "");
            }




        }
        catch (ArgumentException ex)
        {
            ErrorLogger.LogError(ex);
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
        btnUpload.Enabled = StateHelper.user_role == "021" ? false : true;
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
            var reader = DAL.ExecuteReader(con, CommandType.Text, string.Format(@"SELECT Code, FullName  FROM hr_city where `RZoneCode`  =  {0}", zoneCode["Zone"]));
            while (reader.Read())
            {
                _cities.Add(new CascadingDropDownNameValue(reader["FullName"].ToString(), reader["CODE"].ToString()));
            }
        }


        return _cities.ToArray();

    }
    //        protected DataTable GetCommission()
    //        {
    //            DataSet resultSet = new DataSet();
    //            Year = int.Parse(ddlYear.SelectedValue);
    //            Month = int.Parse(ddlMonth.SelectedValue);
    //            int days = DateTime.DaysInMonth(Year, Month);


    //        using (var con = DAL.GetConnection())
    //        {

    //            // int resultCredit = 0;
    //            var rs = con.QueryAsync<string>(@"SELECT DISTINCT `BStationId` FROM lcs_hr.`hr_locationmapping` lm 
    //WHERE lm.GlLocationId IN(SELECT l.LocationID FROM lcs_setup.locations l
    //WHERE l.BILLINGCITYID = (SELECT c.station_id FROM lcs_hr.hr_city c WHERE c.Code = @citycode)) AND BStationId IS NOT NULL; ", new { @citycode = ddlCity.SelectedValue }, commandTimeout: int.MaxValue).Result;



    //            foreach (var item in rs.ToList())
    //            {
    //                stationsIDS.Add(item);
    //            }
    //        }

    //        StringBuilder sb = new StringBuilder();
    //            //if (ddlZone.SelectedValue != "00" && ddlZone.SelectedValue != "")
    //            //{
    //            //    sb.Append("  ec.`RZoneCode` =  @ZoneCode AND ");
    //            //}
    //            //if (ddlCity.SelectedValue != "00" && ddlCity.SelectedValue != "")
    //            //{
    //            //    sb.Append("  a.P_CITY_CODE IN(@cityID) AND ");
    //            //}
    //            //if (ddlCity.SelectedValue == "" && ddlZone.SelectedValue == "")
    //            //{
    //            //    sb.Append("  a.P_CITY_CODE IN(SELECT city_code FROM `lcs_user_location` WHERE Userid = '" + StateHelper.userid + "') AND ");
    //            //}

    //            string sqlQuery = "";

    //            sqlQuery = @"SELECT 
    //z.Region Region,
    //z.FullName Zone,
    //-- rbi.Station_id,
    //o.FullName Station,
    //o.CityType,
    //rbi.Emp_no Employee_Number,
    //p.NAME Employee_Name,
    //p.APPOINT_DATE,
    //p.LEFT_DATE,
    //rbi.Cour_Id Leopard_ID,
    //rbi.Cour_Name Leopard_Name,
    //-- rbi.CodeType,
    //ct.Name Code_Type,
    //rbi.RBIClinetID Project_Client_Account,
    //IF(rbi.RBIExclude=0, 'No',IF(rbi.RBIExclude=1,'Yes','')) RBIExclude ,
    //rbi.ShimpmentType,
    //rbi.WeightSlab,
    //-- rbi.ShipmentTypeID,
    //rbi.ShipmentCategory Service,
    //rbi.client_id Account_Number,
    //rbi.ClientName,
    //rbi.ClientAcntOpen,
    //rbi.ClientStatus,
    //rbi.OldRateID,
    //rbi.RateID,
    //rbi.CN_Number ,
    //rbi.Total_Amount,
    //rbi.Total_Weight ,
    //rbi.OldIncentive ShipIncentive ,
    //rbi.NewIncentive RBIIncentive,
    //rbi.FinalIncentive FinalIncentive 



    //FROM lcs_hr.hr_rbi_incentive_detail rbi
    //LEFT JOIN lcs_hr.hr_employeepersonaldetail p ON rbi.Emp_No=p.EMP_NO AND p.LEFT_DATE IS NULL
    //LEFT JOIN lcs_hr.couriercodetype ct ON rbi.CodeType=ct.Id
    //INNER JOIN lcs_hr.hr_city o ON rbi.Station_id=o.station_id
    //INNER JOIN lcs_hr.hr_regionalzones z ON o.RZoneCode=z.Code


    //WHERE 
    //1=1
    //AND rbi.year=@year
    //AND rbi.month=@month
    //AND rbi.Station_id IN (@cityID)

    //;";


    //            List<MySqlParameter> _params = new List<MySqlParameter>();
    //            using (var con = DAL.GetConnection())
    //            {
    //                _params.Add(new MySqlParameter("@year", Year));
    //                _params.Add(new MySqlParameter("@month", Month));
    //               // _params.Add(new MySqlParameter("@exec", StateHelper.user_role == "023" ? "1" : "0"));
    //                _params.Add(new MySqlParameter("@cityID", stationsIDS));
    //                //_params.Add(new MySqlParameter("@ZoneCode", ddlZone.SelectedValue.Trim()));
    //                _params.Add(new MySqlParameter("@daysInMonth", days));

    //                resultSet = DAL.ExecuteDataset(con, CommandType.Text, string.Format(sqlQuery, sb.ToString()), _params.ToArray());

    //                if (resultSet != null)
    //                {
    //                    if (resultSet.Tables[0].Rows.Count == 0)
    //                    {
    //                        throw new ArgumentException("No records found");
    //                    }
    //                    //else
    //                    //{
    //                    //    foreach (DataRow dr in resultSet.Tables[1].Rows)
    //                    //    {
    //                    //        DataRow[] findrow = resultSet.Tables[0].Select("cour_id='"+dr[0].ToString()+"'");
    //                    //        if (findrow != null && findrow.Count() > 0)
    //                    //        {
    //                    //                if (dr[1].ToString() == "D")
    //                    //                {
    //                    //                    findrow[0]["DOM_Stickers"] = dr[2];
    //                    //                }
    //                    //                else if(dr[1].ToString() == "L")
    //                    //                {
    //                    //                    findrow[0]["LOCAL_Stickers"] = dr[2];
    //                    //                }
    //                    //        }
    //                    //        else
    //                    //        {
    //                    //            // add row here
    //                    //        }
    //                    //    }
    //                    //    resultSet.Tables[1].AcceptChanges();
    //                    //}
    //                }
    //                else
    //                {
    //                    throw new ArgumentException("No records found");
    //                }

    //            }
    //            return resultSet.Tables[0];
    //        }

    protected DataTable GetCommission()
    {
        DataSet resultSet = new DataSet();
        Year = int.Parse(ddlYear.SelectedValue);
        Month = int.Parse(ddlMonth.SelectedValue);
        int days = DateTime.DaysInMonth(Year, Month);

        List<string> stationsIDS = new List<string>(); // Ensure this is initialized

        using (var con = DAL.GetConnection())
        {
            // Fetch BStationId asynchronously and use await instead of .Result
            var rs = con.Query<string>(@"
            SELECT DISTINCT BStationId 
            FROM lcs_hr.hr_locationmapping lm 
            WHERE lm.GlLocationId IN (
                SELECT l.LocationID 
                FROM lcs_setup.locations l
                WHERE l.BILLINGCITYID = (
                    SELECT c.station_id 
                    FROM lcs_hr.hr_city c 
                    WHERE c.Code = @citycode
                )
            ) AND BStationId IS NOT NULL;",
                new { @citycode = ddlCity.SelectedValue }, commandTimeout: int.MaxValue);

            stationsIDS.AddRange(rs.ToList());
        }

        if (stationsIDS.Count == 0)
        {
            throw new ArgumentException("No stations found.");
        }

        string stationsIdList = string.Join(",", stationsIDS); // Convert list to a comma-separated string

        string sqlQuery = @"SELECT 
    z.Region                            AS Region,
    z.FullName                          AS Zone,
    c.FullName                          AS Station,
    c.CityType                          AS CityType,
    cc.cn_number			AS CN_Number,
    cc.Billing_Type			AS Billing_Type,
    -- Employee Details (optional)
    -- rbi.Emp_no                       AS Employee_Number,
    -- p.NAME                           AS Employee_Name,
    -- p.APPOINT_DATE,
    -- p.LEFT_DATE,
    
    cc.Cour_Id                          AS Leopard_ID,
    cc.Cour_Name                        AS Leopard_Name,
    ct.Name                             AS Code_Type,
    cc.client_id                        AS Client_Account,
    
    -- Shipment Details
    cc.Shipment_type                    AS Shipment_Type,
    cc.billing_date                     AS Billing_Date,
    cc.no_of_peices                     AS No_of_Pieces,
    cc.Weight_KG                        AS Weight_KG,
    cc.Weight_Type                      AS Weight_Type,
    cc.Weight_Bucket                    AS Weight_Bucket,
    cc.rate                             AS Rate,
    cc.dec_value                        AS Declared_Value,
    cc.Insurance_Premium_Amt            AS Insurance_Premium_Amt,
    cc.Gross_Amount                     AS Gross_Amount,
    cc.Criteria                         AS Criteria,
    cc.Commission_Rate                  AS Commission_Rate,
    cc.BaseCommission                   AS Base_Commission,
    cc.MTDWeight_Bucket                 AS MTD_Weight_Bucket,
    cc.MTDCommission                    AS MTD_Commission,
    cc.InsuranceCommission              AS Insurance_Commission,
    cc.VASCommission_Rate               AS VAS_Commission_Rate,
    cc.VASAmount                        AS VAS_Amount,
    cc.VASShipment                      AS VAS_Shipment,
    cc.VASCommission                    AS VAS_Commission,
    cc.mtd_Amount                       AS MTD_Amount,
    cc.TotalCommission                  AS Total_Commission

FROM 
    lcs_hr.hr_cash_consignments cc
    -- LEFT JOIN lcs_hr.hr_employeepersonaldetail p 
    -- ON rbi.Emp_No = p.EMP_NO AND p.LEFT_DATE IS NULL
    LEFT JOIN hr_city c ON cc.Station_id = c.station_id
    LEFT JOIN lcs_hr.hr_employeeroutecode rc 
        ON cc.cour_id = rc.RouteCode 
        AND c.Code = rc.citycode 
        AND rc.ToDate IS NULL

    LEFT JOIN lcs_hr.couriercodetype ct ON rc.CodeType = ct.Id
    INNER JOIN lcs_hr.hr_regionalzones z ON c.RZoneCode = z.Code

WHERE 
   cc.billing_date BETWEEN 
   DATE_SUB(DATE(CONCAT(@year, '-', LPAD(@month, 2, '0'), '-21')), INTERVAL 1 MONTH)
   AND DATE(CONCAT(@year, '-', LPAD(@month, 2, '0'), '-20'))
        AND cc.Station_id IN (" + stationsIdList + @");"; // Use the list of stations

        List<MySqlParameter> _params = new List<MySqlParameter>();
        using (var con = DAL.GetConnection())
        {
            _params.Add(new MySqlParameter("@year", Year));
            _params.Add(new MySqlParameter("@month", Month));
            _params.Add(new MySqlParameter("@daysInMonth", days));

            resultSet = DAL.ExecuteDataset(con, CommandType.Text, sqlQuery, _params.ToArray());

            if (resultSet != null && resultSet.Tables[0].Rows.Count > 0)
            {
                return resultSet.Tables[0];
            }
            else
            {
                throw new ArgumentException("No records found");
            }
        }
    }


}