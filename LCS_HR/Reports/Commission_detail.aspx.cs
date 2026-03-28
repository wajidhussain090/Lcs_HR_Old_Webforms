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

public partial class commissiondetails : Page
{

    int Year;
    int Month;


    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Monthly Commission Detail";
        DataRow dr = LCS.checkrights("004", "002", "008"); page_id = "004002008";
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
    protected DataTable GetCommission()
    {
        DataSet resultSet = new DataSet();
        Year = int.Parse(ddlYear.SelectedValue);
        Month = int.Parse(ddlMonth.SelectedValue);
        int days = DateTime.DaysInMonth(Year, Month);
        StringBuilder sb = new StringBuilder();
        if (ddlZone.SelectedValue != "00" && ddlZone.SelectedValue != "")
        {
            sb.Append("  ec.`RZoneCode` =  @ZoneCode AND ");
        }
        if (ddlCity.SelectedValue != "00" && ddlCity.SelectedValue != "")
        {
            sb.Append("  a.P_CITY_CODE IN(@cityID) AND ");
        }
        if (ddlCity.SelectedValue == "" && ddlZone.SelectedValue == "")
        {
            sb.Append("  a.P_CITY_CODE IN(SELECT city_code FROM `lcs_user_location` WHERE Userid = '" + StateHelper.userid + "') AND ");
        }
        string sqlQuery = "";

        sqlQuery = @"SELECT xbb.*, xbb.Total_Comm - xbb.Deduction AS PayAble_commission
FROM 
(   
 SELECT xb.* , 
(xb.DomesticCredit + xb.LocalCredit + xb.OverlandCredit + xb.LocalDelivery + xb.IntlCredit + xb.DomesticDelivery
 + xb.CODDelivery + xb.OverlandDelivery + xb.Overnight + xb.LeopardsBox1KG + xb.LeopardsBox2KG + xb.LeopardsBox5KG 
 + xb.LeopardsBox10KG + xb.LeopardsBox15KG + xb.LeopardsBox25KG + xb.Flyer + xb.Economy + xb.Overland + xb.PrePaid + xb.Giftwift 
 + xb.International + xb.OverlandDispatchProper + xb.OverlandDispatchTransit + xb.OverlandArrival +  xb.MOFA + xb.Rms_Cod_Booking

 + xb.AllInOne + xb.DocumnetCare + xb.MTD + xb.VAS + xb.IntlDox + xb.IntlEconomy  + xb.IntlParcel + xb.ONUpto1kg + xb.ONAbove1kg + xb.ONUpto1kgRetailCOD + xb.ONAbove1kgRetailCOD 
 + xb.EconomyRetail  + xb.YB1KGRetail  + xb.YB2KGRetail  + xb.YB5KGRetail  + xb.YB10KGRetail 
 + xb.YB15KGRetail  + xb.YB25KGRetail + xb.MyCollect  + xb.Attestation

 + xb.CEB_UpTo_2Kg + xb.CEB_Above_2Kg + xb.Cor_Economy_Booking + xb.Cor_Ole_Booking
 + xb.CEB_Upto_2KG_Exis + xb.CEB_Upto_2KG_New + xb.CEB_Above_2Kg_Exis + xb.CEB_Above_2Kg_New + xb.ECON_Credit_Booking_Exis + xb.ECON_Credit_Booking_New
 + xb.OLE_CORP_Booking_Exis + xb.OLE_CORP_Booking_New + xb.Project_Local_Exis + xb.Project_Local_New + xb.Project_Domestic_Exis + xb.Project_Domestic_New
 + xb.CASH_EXP_BKG_UpTo_2Kg 
 + xb.CASH_EXP_BKG_Above_2Kg + xb.CASH_Leop_BOX_Above_2Kg + xb.CASH_Economy_Booking + xb.CASH_OLE_Booking 
 + xb.Adjustment+xb.Insurance_Incentive 

 + xb.Credit_Debit_Card + xb.ECommerce_Zero_COD + xb.Passport + xb.CNIC_Card +xb.Return_E_Com + xb.Pickup_Leopard

+ xb.COD_Bonus + xb.COD_Deduction 

) AS Total_Comm  FROM (

SELECT
di.`Name` AS Division,
ec.FullName AS City,
l.LocationName AS `Location`,
a.emp_glcode AS `EmpGLCode`,
GROUP_CONCAT(DISTINCT cp.`Cour_id`) AS `CourIds`,
IF(d.Courier_Dept='Y',a.EMP_NO,'') AS SSCode,
IF(d.Courier_Dept='N',a.EMP_NO,'') AS `Employee_No`,
-- a.EMP_NO AS `Employee_No`,
a.APPOINT_DATE AS `AppointDate`,
a.LEFT_DATE AS `LeftDate`,
a.EMP_STATUS AS `Status`,
a.NAME AS `Name`,
a.F_NAME AS `FatherName`,
pd.`PDName` AS Department,
d.FullName AS Sub_Department,
j.FullName AS `Designation`,
CONCAT ( MONTHNAME(STR_TO_DATE(cp.`Month`, '%m')) ,' - ',cp.Year) AS `Month`,
SUM(cp.DOM_CREDIT) AS `DomesticCredit`,
SUM(cp.LOCAL_CREDIT) AS `LocalCredit`,
SUM(cp.OLE_Credit_Booking) AS `OverlandCredit`,
SUM(cp.LOCAL_DLD) AS `LocalDelivery`,
SUM(cp.INTL_CREDIT) AS `IntlCredit`,
SUM(cp.DomesticDelivery) AS `DomesticDelivery`,
SUM(cp.COD) AS `CODDelivery`,
SUM(cp.OLE_Delivery) AS `OverlandDelivery`,
SUM(cp.OVERNIGHT) AS `Overnight`,
SUM(cp.YB1KG) AS `LeopardsBox1KG`,
SUM(cp.YB2KG) AS `LeopardsBox2KG`,
SUM(cp.YB5KG) AS `LeopardsBox5KG`,
SUM(cp.YB10KG) AS `LeopardsBox10KG`,
SUM(cp.YB15KG) AS `LeopardsBox15KG`,
SUM(cp.YB25KG) AS `LeopardsBox25KG`,
SUM(cp.FLAYER) AS `Flyer`,
SUM(cp.DETAIN) AS `Economy`,
SUM(cp.OVERLAND) AS `Overland`,
SUM(cp.PREPAID) AS `PrePaid`,
SUM(cp.LOVELINE) AS `Giftwift`,
SUM(cp.INTL_CASH) AS `International`,
SUM(cp.OLE_Dispatch_Proper) AS `OverlandDispatchProper`,
SUM(cp.OLE_Transit_Dispatch) AS `OverlandDispatchTransit`,
SUM(cp.OLE_Delivery_OPS) AS `OverlandArrival`,
SUM(IFNULL(cp.MOFA_OTO,0.00)+IFNULL(cp.MOFA_OTD,0.00)) AS MOFA,
SUM(cp.Rms_Cod_Booking) AS `Rms_Cod_Booking`,

SUM(cp.AllInOne) AS AllInOne,
SUM(cp.DocumnetCare ) AS DocumnetCare ,
SUM(cp.MTD) AS MTD,
SUM(cp.VAS) AS VAS,
SUM(cp.IntlDox) AS IntlDox,
SUM(cp.IntlEconomy) AS IntlEconomy,
SUM(cp.IntlParcel) AS IntlParcel,
SUM(cp.ONUpto1kg) AS ONUpto1kg,
SUM(cp.ONAbove1kg) AS ONAbove1kg,
SUM(cp.ONUpto1kgRetailCOD) AS ONUpto1kgRetailCOD,
SUM(cp.ONAbove1kgRetailCOD) AS ONAbove1kgRetailCOD,
SUM(cp.EconomyRetail) AS EconomyRetail,
SUM(cp.YB1KGRetail) AS YB1KGRetail,
SUM(cp.YB2KGRetail) AS YB2KGRetail,
SUM(cp.YB5KGRetail) AS YB5KGRetail,
SUM(cp.YB10KGRetail) AS YB10KGRetail,
SUM(cp.YB15KGRetail) AS YB15KGRetail,
SUM(cp.YB25KGRetail) AS YB25KGRetail,
SUM(cp.MyCollect) AS MyCollect,
SUM(cp.Attestation) AS Attestation,


SUM(cp.`CEB_UpTo_2Kg`) AS CEB_UpTo_2Kg,
SUM(cp.`CEB_Above_2Kg`) AS CEB_Above_2Kg,
SUM(cp.`Cor_Economy_Booking`) AS Cor_Economy_Booking,
SUM(cp.`Cor_Ole_Booking`) AS Cor_Ole_Booking,

SUM(cp.`CEB_Upto_2KG_Exis`) AS CEB_Upto_2KG_Exis,
SUM(cp.`CEB_Upto_2KG_New`) AS CEB_Upto_2KG_New,
SUM(cp.`CEB_Above_2Kg_Exis`) AS CEB_Above_2Kg_Exis,
SUM(cp.`CEB_Above_2Kg_New`) AS CEB_Above_2Kg_New,
SUM(cp.`ECON_Credit_Booking_Exis`) AS ECON_Credit_Booking_Exis,
SUM(cp.`ECON_Credit_Booking_New`) AS ECON_Credit_Booking_New,
SUM(cp.`OLE_CORP_Booking_Exis`) AS OLE_CORP_Booking_Exis,
SUM(cp.`OLE_CORP_Booking_New`) AS OLE_CORP_Booking_New,
SUM(cp.`Project_Local_Exis`) AS Project_Local_Exis,
SUM(cp.`Project_Local_New`) AS Project_Local_New,
SUM(cp.`Project_Domestic_Exis`) AS Project_Domestic_Exis,
SUM(cp.`Project_Domestic_New`) AS Project_Domestic_New,

SUM(cp.`CASH_EXP_BKG_UpTo_2Kg`) AS CASH_EXP_BKG_UpTo_2Kg,
SUM(cp.`CASH_EXP_BKG_Above_2Kg`) AS CASH_EXP_BKG_Above_2Kg,
SUM(cp.`CASH_Leop_BOX_Above_2Kg`) AS CASH_Leop_BOX_Above_2Kg,
SUM(cp.`CASH_Economy_Booking`) AS CASH_Economy_Booking,
SUM(cp.`CASH_OLE_Booking`) AS CASH_OLE_Booking,
((@daysInMonth - (att.`Sundays`) +att.`adjustmentAbsent`) -att.`Absents`) AS WD
, IFNULL((SELECT adj.Amount  FROM hr_empcommadjdtl adj WHERE adj.YEAR = cp.Year AND adj.MONTH = cp.Month AND adj.Emp_No = a.EMP_NO LIMIT 1),0) AS Adjustment
,SUM(cp.Insurance_Com) AS Insurance_Incentive
,SUM(cp.Retail_Deduction) AS Deduction

,SUM(cp.Credit_Debit_Card) AS Credit_Debit_Card
,SUM(cp.ECommerce_Zero_COD) AS ECommerce_Zero_COD
,SUM(cp.Passport) AS Passport
,SUM(cp.CNIC_Card) AS CNIC_Card
,SUM(cp.Return_E_Com) AS Return_E_Com
,SUM(cp.Pickup_Leopard) AS Pickup_Leopard
,SUM(cp.COD_Bonus) AS COD_Bonus
,(cp.COD_Deduction * -1) AS COD_Deduction

FROM hr_commissionprocess cp  
INNER JOIN lcs_hr.hr_employeepersonaldetail a ON a.EMP_NO = cp.emp_no
LEFT JOIN lcs_hr.hr_employeedepartmentdetails ed ON a.EMP_NO = ed.Emp_No AND ed.ToDate IS NULL
INNER JOIN lcs_hr.`hr_subdepartment` d ON ed.DeptCode = d.`SDID`
INNER JOIN lcs_hr.`hr_parentdepartment` pd ON pd.`PDID`=d.`ParentID`
LEFT JOIN lcs_hr.hr_employeejobdetails jd ON a.EMP_NO = jd.Emp_No AND jd.EffectiveTo IS NULL
LEFT JOIN lcs_hr.hr_jobs j ON jd.JobCode = j.Code
LEFT JOIN lcs_hr.hr_employeelocationdetails el ON a.EMP_NO = el.Emp_No AND el.ToDate IS NULL
LEFT JOIN lcs_setup.locations l ON el.LocationId = l.LocationID
LEFT JOIN lcs_hr.hr_city ec ON a.P_CITY_CODE = ec.Code
LEFT JOIN lcs_hr.`hr_regionalzones` z ON z.`Code` = ec.`RZoneCode`
LEFT JOIN lcs_hr.hr_employeedivisiondetails edi ON a.EMP_NO = edi.Emp_No AND edi.ToDate IS NULL
LEFT JOIN lcs_setup.divisions di ON di.DivisionID = edi.Divisionid
LEFT JOIN `hr_employeeattendanceprocess` att ON att.`emp_no` = cp.EMP_NO AND att.YEAR = @year AND att.MONTH = @month
WHERE
 a.`IsExecutive` = @exec AND
 {0}
cp.Month = @month AND cp.Year = @year
AND(cp.DOM_CREDIT + cp.LOCAL_CREDIT + cp.LOCAL_DLD + cp.DomesticDelivery + cp.INTL_CREDIT + cp.COD + cp.OVERNIGHT + cp.YB1KG + cp.YB2KG + cp.YB5KG + cp.YB10KG + cp.YB25KG + cp.FLAYER + cp.DETAIN + cp.OVERLAND + cp.PREPAID + cp.LOVELINE + cp.INTL_CASH + cp.OLE_Credit_Booking + cp.OLE_Dispatch_Proper + cp.OLE_Transit_Dispatch + cp.OLE_Delivery_OPS + cp.OLE_Delivery + cp.`MOFA_OTD` + cp.`MOFA_OTO`+cp.Rms_Cod_Booking +

cp.`AllInOne` + cp.DocumnetCare + cp.MTD + cp.VAS + cp.IntlDox + cp.IntlEconomy  + cp.IntlParcel + cp.ONUpto1kg + cp.ONAbove1kg + cp.ONUpto1kgRetailCOD + cp.ONAbove1kgRetailCOD +
cp.EconomyRetail  + cp.YB1KGRetail  + cp.YB2KGRetail  + cp.YB5KGRetail  + cp.YB10KGRetail +
cp.YB15KGRetail  + cp.YB25KGRetail + cp.MyCollect  + cp.Attestation +

cp.`CEB_UpTo_2Kg` + cp.`CEB_Above_2Kg` + cp.`Cor_Economy_Booking` + cp.`Cor_Ole_Booking` +
cp.`CEB_Upto_2KG_Exis` + cp.`CEB_Upto_2KG_New` + cp.`CEB_Above_2Kg_Exis` + cp.`CEB_Above_2Kg_New` + cp.`ECON_Credit_Booking_Exis` + cp.`ECON_Credit_Booking_New` +
cp.`OLE_CORP_Booking_Exis` + cp.`OLE_CORP_Booking_New` + cp.`Project_Local_Exis` + cp.`Project_Local_New` + cp.`Project_Domestic_Exis` + cp.`Project_Domestic_New` +
cp.`CASH_EXP_BKG_UpTo_2Kg` + cp.`CASH_EXP_BKG_Above_2Kg` + cp.`CASH_Leop_BOX_Above_2Kg` + cp.`CASH_Economy_Booking` + cp.`CASH_OLE_Booking`+cp.Insurance_Com +cp.Credit_Debit_Card + cp.ECommerce_Zero_COD + cp.Passport + cp.CNIC_Card +cp.Return_E_Com + cp.Pickup_Leopard +  cp.COD_Bonus -  cp.COD_Deduction) <> 0
GROUP BY cp.EMP_NO) AS xb ) AS xbb  ; ";


        List<MySqlParameter> _params = new List<MySqlParameter>();
        using (var con = DAL.GetConnection())
        {
            _params.Add(new MySqlParameter("@year", Year));
            _params.Add(new MySqlParameter("@month", Month));
            _params.Add(new MySqlParameter("@exec", StateHelper.user_role == "023" ? "1" : "0"));
            _params.Add(new MySqlParameter("@cityID", ddlCity.SelectedValue.Trim()));
            _params.Add(new MySqlParameter("@ZoneCode", ddlZone.SelectedValue.Trim()));
            _params.Add(new MySqlParameter("@daysInMonth", days));

            resultSet = DAL.ExecuteDataset(con, CommandType.Text, string.Format(sqlQuery, sb.ToString()), _params.ToArray());

            if (resultSet != null)
            {
                if (resultSet.Tables[0].Rows.Count == 0)
                {
                    throw new ArgumentException("No records found");
                }
                //else
                //{
                //    foreach (DataRow dr in resultSet.Tables[1].Rows)
                //    {
                //        DataRow[] findrow = resultSet.Tables[0].Select("cour_id='"+dr[0].ToString()+"'");
                //        if (findrow != null && findrow.Count() > 0)
                //        {
                //                if (dr[1].ToString() == "D")
                //                {
                //                    findrow[0]["DOM_Stickers"] = dr[2];
                //                }
                //                else if(dr[1].ToString() == "L")
                //                {
                //                    findrow[0]["LOCAL_Stickers"] = dr[2];
                //                }
                //        }
                //        else
                //        {
                //            // add row here
                //        }
                //    }
                //    resultSet.Tables[1].AcceptChanges();
                //}
            }
            else
            {
                throw new ArgumentException("No records found");
            }

        }
        return resultSet.Tables[0];
    }

}