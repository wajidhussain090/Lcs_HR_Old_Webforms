using AjaxControlToolkit;
using Dapper;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Reports_EmployeeCommissionDetail : System.Web.UI.Page
{
    int Year;
    int Month;
    int startday = Convert.ToInt32(ConfigurationManager.AppSettings["CommissionStartDay"].ToString());
    int endday = Convert.ToInt32(ConfigurationManager.AppSettings["CommissionEndDay"].ToString());
    int monthDiff = Convert.ToInt32(ConfigurationManager.AppSettings["CommissionStartDiff"].ToString());
    DateTime tmpstartdt = new DateTime(); // _year, _month + monthDiff, _dayStart
    DateTime tmpenddt = new DateTime(); // _year, _month, _dayEnd
    static string StationID = string.Empty;
    string LocationID = string.Empty;
    string overland_zone = "";
    string overnight_zone = "";
    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Employee Commission Detail";
        DataRow dr = LCS.checkrights("004", "002", "018"); 
        page_id = "004002018";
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
        btnView.Enabled = StateHelper.user_role == "021" ? false : true;
    }

    protected  void btnView_Click(object sender, EventArgs e)
    {
        using (var con = DAL.GetConnection())
        {
            DataTable dt =  GetGridData(con).Result;
            if (dt != null)
            {
                dg1.DataSource = dt;
                dg1.DataBind();
                if (dt.Rows.Count>0)
                {
                    decimal total = dt.AsEnumerable().Sum(row => row.Field<decimal>("CommAmount"));
                    dg1.FooterRow.Cells[9].Text = "Total";
                    dg1.FooterRow.Cells[9].HorizontalAlign = HorizontalAlign.Right;
                    dg1.FooterRow.Cells[10].Text = total.ToString("N2");
                }
                
            }
        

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

    private void GetData()
    {
        LCS.BindYearDropDown(ddlYear);
        LCS.BindMonthDropDown(ddlMonth, StateHelper.workingdate.Month);
        BindParentDept();
    }

    private async Task<DataTable> GetGridData(MySqlConnection con)
    {
        string stationQuery = dept.Checked ||route.Checked ? @"SELECT Station_id FROM lcs_hr.`hr_city` WHERE CODE =@city " : @"SELECT Station_id FROM lcs_hr.`hr_city` WHERE CODE = (SELECT p.`P_CITY_CODE` FROM `hr_employeepersonaldetail` p WHERE p.`EMP_NO` = @empNo); ";
        int days = DateTime.DaysInMonth(Convert.ToInt32(ddlYear.SelectedValue), Convert.ToInt32(ddlMonth.SelectedValue));
        StationID = con.QueryAsync<string>(stationQuery,
            new {@city = ddlCity.SelectedValue, @empNo = txtEmployeeCode.Text }, commandTimeout: int.MaxValue).Result.FirstOrDefault();

        if (emp.Checked&&rowEmp.Visible)
        {
            LocationID = con.QueryAsync<string>(@"SELECT LocationId FROM `hr_employeelocationdetails` l WHERE l.`Emp_No` =  @empNo AND l.`ToDate` IS NULL LIMIT 1; ",
         new { @empNo = txtEmployeeCode.Text }, commandTimeout: int.MaxValue).Result.FirstOrDefault();
        }
        else
        {
            var loc = con.QueryAsync<string>(@"SELECT DISTINCT lm.`GlLocationId` FROM lcs_hr.`hr_locationmapping` lm 
WHERE lm.GlLocationId IN (SELECT l.LocationID FROM lcs_setup.locations l 
WHERE l.BILLINGCITYID=(SELECT c.station_id FROM lcs_hr.hr_city c WHERE c.Code=@citycode)); ", new { @citycode = ddlCity.SelectedValue.ToString() }, commandTimeout: int.MaxValue).Result;

            foreach (var item in loc.ToList())
            {
                LocationID += item.ToString() + ",";
            }
        }

        string getCommQuery = $@"SELECT r.`Emp_No`,p.`NAME`,r.`RouteCode` AS RouteCode ,dep.FullName AS Dept
,l.LocationName
,ol.RateId
,pl.Type
,rt.Name AS RateType
,ol.`No_Of_Shipment`
,ol.Total_Weight
,CASE WHEN pl.RateID IN (6,7) /* AND IFNULL(r.CodeType,0) IN (9) */
THEN /*IF(pl.RateID=6,0.50,0.25)*/ 0 ELSE  pl.rate END AS Rate


,(CASE 
WHEN pl.RateID IN (1,5) THEN (ol.Total_Weight*pl.rate)
WHEN pl.RateID IN (6,7)  /*AND IFNULL(r.CodeType,0) IN (9) */
THEN 0 /*IF(pl.RateID=6,ol.`No_Of_Shipment`*0.50,ol.`No_Of_Shipment`*0.25) */
ELSE (ol.`No_Of_Shipment`*pl.rate) END) AS CommAmount
/*,'' AS WD
,'' As TE
,'' OLECOMM
*/
FROM `hr_employeepersonaldetail` p
INNER JOIN `hr_employeeroutecode` r ON r.`Emp_No` = p.`EMP_NO` AND r.`ToDate` IS NULL  AND IFNULL(r.CodeType,0) NOT IN (3) 
INNER JOIN hr_employeedepartmentdetails deptDet ON p.EMP_NO = deptDet.Emp_No  AND deptDet.`ToDate` IS NULL
INNER  JOIN hr_subdepartment dep ON deptDet.DeptCode = dep.sdid
LEFT JOIN `hr_olecommission` ol ON ol.CourierId = r.`RouteCode` AND ol.Commonth = {ddlMonth.SelectedValue} AND ol.Comyear = {ddlYear.SelectedValue}  AND ol.StationId IN ({StationID})
INNER JOIN `hr_commissionpolicy` pl ON  pl.`RateID` = ol.RateId
INNER JOIN lcs_hr.hr_employeelocationdetails el ON p.EMP_NO=el.Emp_No AND el.ToDate IS NULL
INNER JOIN lcs_setup.locations l ON l.LocationID=el.LocationId
INNER JOIN `hr_ratetype` rt ON rt.ID = pl.RateType
WHERE 
p.`LEFT_DATE` IS NULL ";

        //if (!string.IsNullOrEmpty(ddlZone.SelectedValue) && ddlZone.SelectedValue != "00")
        //{

        //    getCommQuery += " AND rz.`Code`  = '" + ddlZone.SelectedValue + "' ";
        //}
        if (rowDept.Visible)
        {
            if (!string.IsNullOrEmpty(ddlCity.SelectedValue) && ddlCity.SelectedValue != "00")
            {
                getCommQuery += "  AND p.`P_CITY_CODE` = '" + ddlCity.SelectedValue.Trim() + "'";

            }
            else
            {
                getCommQuery += "  AND  p.`P_CITY_CODE`  in (SELECT city_code FROM `lcs_user_location` WHERE Userid = '" + StateHelper.userid + "')";
            }

            if (!rowRoute.Visible)
            {
                if(!string.IsNullOrEmpty(ddlPDept.SelectedValue) && ddlPDept.SelectedValue!="0")
                {
                    getCommQuery += " and dep.ParentID = " + ddlPDept.SelectedValue+" ";
                }

                if (!string.IsNullOrEmpty(ddlDepartments.SelectedValue))
                {
                    if (ddlDepartments.SelectedValue.Trim() != "0")
                    {
                        getCommQuery += " and dep.sdid = '" + ddlDepartments.SelectedValue.Trim() + "'";

                    }
                }
            }
           
        }

        if (rowRoute.Visible)
        {
            if (!string.IsNullOrEmpty(txtRouteCode.Text))
            {
                getCommQuery += " and r.`RouteCode` = '" + txtRouteCode.Text + "'";
            }
        }



        if (rowEmp.Visible)
        {
            if (!string.IsNullOrEmpty(txtEmployeeCode.Text))
            {
                getCommQuery += " and  p.`EMP_NO` = '" + txtEmployeeCode.Text + "'";

            }
        }

        getCommQuery += " GROUP BY p.`EMP_NO`,r.`RouteCode`,ol.RateID  ORDER BY p.`EMP_NO` ASC; ";


        DataTable dtBookingAndDeliveryIncentive = DAL.ExecuteDataTable(con, CommandType.Text, getCommQuery);


        var oleEmployeesList = await con.QueryAsync<OLEEmpList>($@"SELECT  el.Emp_no,p1.`NAME` AS EmpName,p1.P_CITY_CODE AS CityId,l.`LocationId`,loc.`LocationName`,dept.DeptCode 
,d1.`FullName` AS Courier_Dept
,((@days-att.`Sundays` + att.`adjustmentAbsent`) - att.`Absents`) AS WD
,el.`IsEligible` ,CommissionId 
FROM `hr_empcommissioneligibility` el
INNER JOIN `hr_employeepersonaldetail` p1 ON p1.`EMP_NO` = el.`Emp_no`
INNER JOIN lcs_hr.`hr_employeelocationdetails` l ON el.`Emp_no` = l.`Emp_No` AND l.`ToDate` IS NULL 
INNER JOIN `hr_employeeattendanceprocess` att ON att.`emp_no` = el.`Emp_no` AND YEAR = @year AND MONTH = @month
INNER JOIN hr_employeedepartmentdetails dept ON el.EMP_NO = dept.Emp_No  AND dept.`ToDate` IS NULL
INNER  JOIN hr_subdepartment d1 ON dept.DeptCode = d1.`SDID`
INNER JOIN `lcs_setup`.`locations` loc ON loc.`LocationID` = l.`LocationId`
WHERE `CommissionId` IN (2,3,4) AND `IsEligible` = TRUE AND l.`LocationId` IN ({LocationID.TrimEnd(',')})  ", new { @year = ddlYear.SelectedValue, @month = ddlMonth.SelectedValue, @loc = LocationID.TrimEnd(','), @days = days }, commandTimeout: int.MaxValue);



    var objOLE = await con.QueryAsync<OLECommission>(@"SELECT RateID, `GlLocationId`,SUM(`OleCommission`) AS OleCommission FROM `hr_olecommissionprocess` WHERE YEAR = @year AND MONTH = @month AND RateId IN ( 2,3,4 )AND `GlLocationId` IN (SELECT DISTINCT lm.`GlLocationId` FROM lcs_hr.`hr_locationmapping` lm 
    WHERE lm.GlLocationId IN(SELECT l.LocationID FROM lcs_setup.locations l
    WHERE l.BILLINGCITYID = (SELECT c.station_id FROM lcs_hr.hr_city c WHERE c.Code = @city))) GROUP BY `GlLocationId`,RateId ORDER BY RateID;", new { @year = ddlYear.SelectedValue, @month = ddlMonth.SelectedValue, @city = rowEmp.Visible && oleEmployeesList.Count()>0 ?  oleEmployeesList.FirstOrDefault().CityId : ddlCity.SelectedValue.ToString() }, commandTimeout: int.MaxValue);



        List<OLEEmpList> tempList1 = new List<OLEEmpList>();
        List<OLEEmpList> tempList2 = new List<OLEEmpList>();
        List<OLEEmpList> finalList = new List<OLEEmpList>();

        foreach (var item in objOLE)
        {
            var emps = oleEmployeesList.Where(x => x.LocationId == item.GlLocationId && x.CommissionId == item.RateID).ToList();
            if (emps.Count > 0)
            {
                if (emps.Sum(x => x.WD) > 0)
                {
                    var comm = item.oleCommission / emps.Sum(x => x.WD);
                    emps.ForEach(x =>
                    {
                        if (item.RateID==2)
                        {
                            x.OLEDispatchProperAmount = x.WD * comm;
                        }
                        else if (item.RateID == 3)
                        {
                            x.OLETransitDispatchAmount = x.WD * comm;
                        }
                        else if (item.RateID == 4)
                        {
                            x.OLEDeliveryOPSAmount = x.WD * comm;
                        }
                    });
                }
               tempList1.AddRange(emps);
                //CommID2To4Emp.AddRange(emps);
            }
          
        }


        foreach (var item in oleEmployeesList.GroupBy(x => new { x.Emp_no, x.Cour_id }))
        {
            var obj = new OLEEmpList();
            obj.Emp_no = item.Key.Emp_no;
            obj.EmpName = item.FirstOrDefault().EmpName;
            obj.OLEDispatchProperAmount = item.Sum(x => x.OLEDispatchProperAmount);
            obj.OLETransitDispatchAmount = item.Sum(x => x.OLETransitDispatchAmount);
            obj.OLEDeliveryOPSAmount = item.Sum(x => x.OLEDeliveryOPSAmount);
            obj.OLE_Delivery = item.Sum(x => x.OLE_Delivery);
            obj.Cour_id = item.Key.Cour_id;
            obj.IsEligible = item.FirstOrDefault().IsEligible;
            obj.WD = item.FirstOrDefault().WD;
            obj.DeptCode = item.FirstOrDefault().DeptCode;
            obj.Courier_Dept = item.FirstOrDefault().Courier_Dept;
            obj.LocationName = item.FirstOrDefault().LocationName;
            tempList2.Add(obj);
        }

        if (!string.IsNullOrEmpty(ddlDepartments.SelectedValue) && rowDept.Visible)
        {
            if (!string.IsNullOrEmpty(ddlDepartments.SelectedValue.Trim()) && ddlDepartments.SelectedValue.Trim() != "00")
            {
              finalList =   tempList2.Where(x => x.DeptCode == ddlDepartments.SelectedValue.ToString().Trim()).ToList();

            }
        }
        else
        {
            finalList = tempList2;
        }

        if (rowEmp.Visible)
        {
            if (!string.IsNullOrEmpty(txtEmployeeCode.Text))
            {
                finalList = tempList2.Where(x => x.Emp_no == txtEmployeeCode.Text).ToList();

            }
        }


        dgvOverland.DataSource = finalList;
        dgvOverland.DataBind();


        if (finalList.Count>0)
        {
            decimal totalDP = finalList.Sum(x => x.OLEDispatchProperAmount);
            decimal totalTD = finalList.Sum(x => x.OLETransitDispatchAmount);
            decimal totalDV = finalList.Sum(x => x.OLEDeliveryOPSAmount);
            dgvOverland.FooterRow.Cells[4].Text = "Total";
            dgvOverland.FooterRow.Cells[5].HorizontalAlign = HorizontalAlign.Left;
            dgvOverland.FooterRow.Cells[5].Text = totalDP.ToString("N2");
            dgvOverland.FooterRow.Cells[6].HorizontalAlign = HorizontalAlign.Left;
            dgvOverland.FooterRow.Cells[6].Text = totalTD.ToString("N2");
            dgvOverland.FooterRow.Cells[7].HorizontalAlign = HorizontalAlign.Left;
            dgvOverland.FooterRow.Cells[7].Text = totalDV.ToString("N2");
        }


        string getCODCommQuery = $@"SELECT  r.`Emp_No`,p.`NAME`,dep.FullName AS Dept
,l.`LocationName`
,c.`FullName` AS City
,r.`RouteCode`
,'COD' AS TYPE
,cm.`Commission`  AS CommAmount
FROM `hr_codcommission` cm
INNER JOIN `hr_city` c ON UCASE(c.`FullName`) = UCASE(cm.`City`)
INNER JOIN `hr_employeeroutecode` r ON r.`RouteCode` = cm.`Cour_id` AND r.`ToDate` IS NULL  AND r.`citycode` = c.`Code`
INNER JOIN `hr_employeepersonaldetail` p ON p.`EMP_NO` = r.`Emp_No`
INNER JOIN hr_employeedepartmentdetails deptDet ON p.EMP_NO = deptDet.Emp_No  AND deptDet.`ToDate` IS NULL
INNER  JOIN hr_subdepartment dep ON deptDet.DeptCode = dep.`SDID` 
INNER JOIN lcs_hr.hr_employeelocationdetails ld ON p.EMP_NO=ld.Emp_No AND ld.ToDate IS NULL
INNER JOIN lcs_setup.locations l ON l.LocationID=ld.LocationId
WHERE YEAR = {ddlYear.SelectedValue} AND MONTH = {ddlMonth.SelectedValue} ";
        if (rowDept.Visible)
        {
            if (!string.IsNullOrEmpty(ddlCity.SelectedValue) && ddlCity.SelectedValue != "00")
            {
                getCODCommQuery += "  AND p.`P_CITY_CODE` = '" + ddlCity.SelectedValue.Trim() + "'";

            }
            else
            {
                getCODCommQuery += "  AND  p.`P_CITY_CODE`  in (SELECT city_code FROM `lcs_user_location` WHERE Userid = '" + StateHelper.userid + "')";
            }
            if (!rowRoute.Visible)
            {
                if(!string.IsNullOrEmpty(ddlPDept.SelectedValue) && ddlPDept.SelectedValue!="0")
                {
                    getCODCommQuery += " AND dep.`ParentID`="+ddlPDept.SelectedValue+" ";
                }

                if (!string.IsNullOrEmpty(ddlDepartments.SelectedValue))
            {
                if (ddlDepartments.SelectedValue.Trim() != "0")
                {
                    getCODCommQuery += " and dep.`Code` = '" + ddlDepartments.SelectedValue.Trim() + "'";

                }
            }
        }
        }

        if (rowRoute.Visible)
        {
            if (!string.IsNullOrEmpty(txtRouteCode.Text))
            {
                getCODCommQuery += " and r.`RouteCode` = '" + txtRouteCode.Text + "'";
            }
        }
        if (rowEmp.Visible)
        {
            if (!string.IsNullOrEmpty(txtEmployeeCode.Text))
            {
                getCODCommQuery += " and  r.`EMP_NO` = '" + txtEmployeeCode.Text + "'";

            }
        }

        DataTable dtCODIncentive = DAL.ExecuteDataTable(con, CommandType.Text, getCODCommQuery);
        dgvCOD.DataSource = dtCODIncentive;
        dgvCOD.DataBind();


        /*Cash Incentive Calculation*/
        string getCashCommEmployees = $@"SELECT   r.emp_no,p.`NAME`,dep.`FullName` AS Dept
,l.`LocationName`
, r.RouteCode
FROM hr_employeeroutecode r 
INNER JOIN `hr_employeepersonaldetail` p ON p.`EMP_NO` = r.`Emp_No`
INNER JOIN hr_employeedepartmentdetails deptDet ON p.EMP_NO = deptDet.Emp_No  AND deptDet.`ToDate` IS NULL
INNER  JOIN hr_subdepartment dep ON deptDet.DeptCode = dep.`SDID` 
INNER JOIN lcs_hr.hr_employeelocationdetails ld ON p.EMP_NO=ld.Emp_No AND ld.ToDate IS NULL
INNER JOIN lcs_setup.locations l ON l.LocationID=ld.LocationId
WHERE  IFNULL(r.CodeType,0) <> 3 
AND r.`ToDate` IS NULL ";

        if (rowDept.Visible)
        {
            if (!string.IsNullOrEmpty(ddlCity.SelectedValue) && ddlCity.SelectedValue != "00")
            {
                getCashCommEmployees += "   AND r.citycode = '" + ddlCity.SelectedValue.Trim() + "'";

            }
            else
            {
                getCashCommEmployees += "  AND  r.citycode= =  in (SELECT city_code FROM `lcs_user_location` WHERE Userid = '" + StateHelper.userid + "')";
            }
            if (!rowRoute.Visible)
            {
                if(!string.IsNullOrEmpty(ddlPDept.SelectedValue) && ddlPDept.SelectedValue!="0")
                {
                    getCashCommEmployees += " AND dep.`ParentID`="+ddlPDept.SelectedValue+" ";
                }

                if (!string.IsNullOrEmpty(ddlDepartments.SelectedValue))
              {
                if (ddlDepartments.SelectedValue.Trim() != "0")
                {
                    getCashCommEmployees += " and dep.`Code` = '" + ddlDepartments.SelectedValue.Trim() + "'";

                }
              }
        }
        }

        if (rowRoute.Visible)
        {
            if (!string.IsNullOrEmpty(txtRouteCode.Text))
            {
                getCashCommEmployees += " and r.`RouteCode` = '" + txtRouteCode.Text + "'";
            }
        }
        if (rowEmp.Visible)
        {
            if (!string.IsNullOrEmpty(txtEmployeeCode.Text))
            {
                getCashCommEmployees += " and  r.`EMP_NO` = '" + txtEmployeeCode.Text + "'";

            }
        }

        DataTable dtCashIncentiveEmp = DAL.ExecuteDataTable(con, CommandType.Text, getCashCommEmployees);
        dgvCashIncentive.DataSource = dtCashIncentiveEmp;
        dgvCashIncentive.DataBind();

        if (rowRoute.Visible && dtCashIncentiveEmp.Rows.Count ==0)
        {
            var i = new ImageButton();
            i.CommandArgument = "|" + txtRouteCode.Text;
            btnExpand_Click(i, null);
        }


        return dtBookingAndDeliveryIncentive;
    }

    protected void dept_CheckedChanged(object sender, EventArgs e)
    {
       
        rowCity.Visible = true;
        rowDept.Visible = true;
        ddlDepartments.Visible = true;
        lblDept.Visible = true;
        rowEmp.Visible = false;
        rowRoute.Visible = false;
        rowPDept.Visible = true;
        btnView.Enabled = StateHelper.user_role == "021" ? false : true;
        txtEmployeeDescription.Enabled = StateHelper.user_role == "021" ? false : true;
 
    }
    protected void emp_CheckedChanged(object sender, EventArgs e)
    {

     
        rowCity.Visible = false;
        rowDept.Visible = false;
        rowRoute.Visible = false;
        rowPDept.Visible = false;
        rowEmp.Visible = true;
        btnView.Enabled = StateHelper.user_role == "021" ? false : true;
        txtEmployeeDescription.Enabled = StateHelper.user_role == "021" ? false : true;

    }
    protected void route_CheckedChanged(object sender, EventArgs e)
    {
        rowCity.Visible = true;
        rowDept.Visible = true;
        rowRoute.Visible = true;
        rowPDept.Visible = false;
        ddlDepartments.Visible = false;
        lblDept.Visible = false;
        rowEmp.Visible = false;
        btnView.Enabled = StateHelper.user_role == "021" ? false : true;
        txtEmployeeDescription.Enabled = StateHelper.user_role == "021" ? false : true;
    }

    //[WebMethod, System.Web.Script.Services.ScriptMethodAttribute()]
    //public static CascadingDropDownNameValue[] GetZones(string knownCategoryValues, string category)
    //{

    //    List<CascadingDropDownNameValue> _Zones = new List<CascadingDropDownNameValue>();

    //    using (var con = DAL.GetConnection())
    //    {
    //        var reader = DAL.ExecuteReader(con, CommandType.Text, string.Format(@"SELECT CODE, FullName  FROM `hr_regionalzones` WHERE CODE IN (SELECT `RZoneCode` FROM `hr_city` WHERE CODE IN  ({0}))", StateHelper.usercities));
    //        while (reader.Read())
    //        {
    //            _Zones.Add(new CascadingDropDownNameValue(reader["FullName"].ToString(), reader["CODE"].ToString()));
    //        }
    //    }


    //    return _Zones.ToArray();

    //}

    [WebMethod, System.Web.Script.Services.ScriptMethodAttribute()]
    public static CascadingDropDownNameValue[] GetCities(string knownCategoryValues, string category)
    {

        List<CascadingDropDownNameValue> _cities = new List<CascadingDropDownNameValue>();

        using (var con = DAL.GetConnection())
        {
            var reader = DAL.ExecuteReader(con, CommandType.Text, string.Format(@"SELECT Code, FullName  FROM hr_city where Code in ({0})", StateHelper.usercities));
            while (reader.Read())
            {
                _cities.Add(new CascadingDropDownNameValue(reader["FullName"].ToString(), reader["CODE"].ToString()));
            }
        }


        return _cities.ToArray();

    }
    [WebMethod, System.Web.Script.Services.ScriptMethodAttribute()]
    public static CascadingDropDownNameValue[] GetDepartments(string knownCategoryValues, string category)
    {

        List<CascadingDropDownNameValue> _departmentsList = new List<CascadingDropDownNameValue>();
        string sqlQuery = @"SELECT d.Code,d.FullName DeptName FROM hr_department d INNER JOIN hr_city c ON d.city_id = c.Code where d.city_id in (" + StateHelper.usercities + ") and d.city_id=@cityID ORDER BY d.FullName ";
        var cityCode = CascadingDropDown.ParseKnownCategoryValuesString(knownCategoryValues);
        using (var con = DAL.GetConnection())
        {
            var reader = DAL.ExecuteReader(con, CommandType.Text, sqlQuery, new MySqlParameter("@cityID", cityCode["city"]));
            while (reader.Read())
            {
                _departmentsList.Add(new CascadingDropDownNameValue(reader["DeptName"].ToString(), reader["Code"].ToString()));

            }
        }


        return _departmentsList.ToArray();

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

    private void CleanUp()
    {
        txtEmployeeDescription.Clear();
        txtEmployeeCode.Clear();
        txtEmployeeDescription.Focus();
    }

    protected void dgvCashIncentive_RowDataBound(object sender, GridViewRowEventArgs e)
    {
       
    }



    protected void btnExpand_Click(object sender, ImageClickEventArgs e)
    {
        Year = int.Parse(ddlYear.SelectedValue);
        Month = int.Parse(ddlMonth.SelectedValue);


        //change here
 
        tmpstartdt = new DateTime(Year, Month, startday).AddMonths(monthDiff);
        tmpenddt = new DateTime(Year, Month, endday);



     
        //if (((System.Web.UI.WebControls.ImageButton)sender).ImageUrl.Contains("plus"))
        //{
        //    ((System.Web.UI.WebControls.ImageButton)sender).ImageUrl = "/images/minus.png";

            using (var acon = new MySqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["LHR_Billing"].ConnectionString))
            {
                DataTable dtx = DAL.ExecuteDataTable(acon, CommandType.Text, "SELECT c.OVERLAND_ZONE, zc.color_zone  FROM lcs.city c LEFT JOIN zone_color zc ON c.ZONE_ID=zc.city_id WHERE c.CITY_ID='" + StationID + "'");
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





            string cashCom = $@"

SELECT *,'OverNight' AS CommName
,(CASE 
WHEN Service = '500GM' AND Zone = 'Local' THEN 
(SELECT CZ_ON_500_LCL FROM `hr_comm_insentives`)
WHEN Service = '500GM' AND Zone = 'Other Zone' THEN
(SELECT CZ_ON_500_OTHER FROM `hr_comm_insentives`)
WHEN Service = '500GM' AND Zone = 'Same Zone' THEN
(SELECT CZ_ON_500_SAME FROM `hr_comm_insentives`)

WHEN Service = '1KG' AND Zone = 'Local' THEN
(SELECT CZ_ON_KG_LCL FROM `hr_comm_insentives`)
WHEN Service = '1KG' AND Zone = 'Other Zone' THEN
(SELECT CZ_ON_KG_OTHER FROM `hr_comm_insentives`)
WHEN Service = '1KG' AND Zone = 'Same Zone' THEN
(SELECT CZ_ON_KG_SAME FROM `hr_comm_insentives`)

WHEN Service = 'ADDKG' AND Zone = 'Local' THEN
(SELECT CZ_ON_AKG_LCL FROM `hr_comm_insentives`)
WHEN Service = 'ADDKG' AND Zone = 'Other Zone' THEN
(SELECT CZ_ON_AKG_OTHER FROM `hr_comm_insentives`)
WHEN Service = 'ADDKG' AND Zone = 'Same Zone' THEN
(SELECT CZ_ON_AKG_SAME FROM `hr_comm_insentives`)
ELSE 0 END) AS Rate

,(CASE 
WHEN Service = '500GM' AND Zone = 'Local' THEN 
(amount * (SELECT CZ_ON_500_LCL FROM `hr_comm_insentives`))/100
WHEN Service = '500GM' AND Zone = 'Other Zone' THEN
(amount * (SELECT CZ_ON_500_OTHER FROM `hr_comm_insentives`))/100
WHEN Service = '500GM' AND Zone = 'Same Zone' THEN
(amount * (SELECT CZ_ON_500_SAME FROM `hr_comm_insentives`))/100

WHEN Service = '1KG' AND Zone = 'Local' THEN
(amount * (SELECT CZ_ON_KG_LCL FROM `hr_comm_insentives`))/100
WHEN Service = '1KG' AND Zone = 'Other Zone' THEN
(amount * (SELECT CZ_ON_KG_OTHER FROM `hr_comm_insentives`))/100
WHEN Service = '1KG' AND Zone = 'Same Zone' THEN
(amount * (SELECT CZ_ON_KG_SAME FROM `hr_comm_insentives`))/100

WHEN Service = 'ADDKG' AND Zone = 'Local' THEN
(amount * (SELECT CZ_ON_AKG_LCL FROM `hr_comm_insentives`))/100
WHEN Service = 'ADDKG' AND Zone = 'Other Zone' THEN
(amount * (SELECT CZ_ON_AKG_OTHER FROM `hr_comm_insentives`))/100
WHEN Service = 'ADDKG' AND Zone = 'Same Zone' THEN
(amount * (SELECT CZ_ON_AKG_SAME FROM `hr_comm_insentives`))/100
ELSE 0 END) AS CommAmt 
FROM (
SELECT hcc.cour_id, IF(hcc.Weight < 501, '500GM', IF(hcc.Weight > 500 AND hcc.Weight < 1001, '1KG', 'ADDKG')) AS Service, 
IF(hcc.Station_id = hcc.dest_City_id, 'Local', IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone','Other Zone')) AS Zone,
SUM(hcc.amount) amount 
FROM hr_cash_consignments hcc WHERE hcc.Station_id='{StationID}' AND hcc.billing_date
BETWEEN '{tmpstartdt.ToString("yyyy-MM-dd")}' AND '{tmpenddt.ToString("yyyy-MM-dd")}' AND hcc.Shipment_id IN ('17','9')  AND cour_id = '{((ImageButton)sender).CommandArgument.Split('|')[1]}'
GROUP BY hcc.cour_id, Zone,Service ) AS xb GROUP BY xb.cour_id,xb.Zone,xb.Service  

UNION ALL
-- LB1KG
SELECT *,'LB1KG' AS CommName
,(CASE 
WHEN Service = 'KG' AND Zone = 'Local' THEN 
(SELECT CZ_YB_1KG_LCL FROM `hr_comm_insentives`)
WHEN Service = 'KG' AND Zone = 'Other Zone' THEN
(SELECT CZ_YB_1KG_OTHER FROM `hr_comm_insentives`)
WHEN Service = 'KG' AND Zone = 'Same Zone' THEN
(SELECT CZ_YB_1KG_SAME FROM `hr_comm_insentives`)


WHEN Service = 'ADDKG' AND Zone = 'Local' THEN
(SELECT CZ_YB_1KG_LCL FROM `hr_comm_insentives`)
WHEN Service = 'ADDKG' AND Zone = 'Other Zone' THEN
(SELECT CZ_YB_1KG_OTHER FROM `hr_comm_insentives`)
WHEN Service = 'ADDKG' AND Zone = 'Same Zone' THEN
(SELECT CZ_YB_1KG_SAME FROM `hr_comm_insentives`)
ELSE 0 END) AS Rate

,(CASE 
WHEN Service = 'KG' AND Zone = 'Local' THEN 
(amount * (SELECT CZ_YB_1KG_LCL FROM `hr_comm_insentives`))/100
WHEN Service = 'KG' AND Zone = 'Other Zone' THEN
(amount * (SELECT CZ_YB_1KG_OTHER FROM `hr_comm_insentives`))/100
WHEN Service = 'KG' AND Zone = 'Same Zone' THEN
(amount * (SELECT CZ_YB_1KG_SAME FROM `hr_comm_insentives`))/100



WHEN Service = 'ADDKG' AND Zone = 'Local' THEN
(amount * (SELECT CZ_YB_1KG_LCL FROM `hr_comm_insentives`))/100
WHEN Service = 'ADDKG' AND Zone = 'Other Zone' THEN
(amount * (SELECT CZ_YB_1KG_OTHER FROM `hr_comm_insentives`))/100
WHEN Service = 'ADDKG' AND Zone = 'Same Zone' THEN
(amount * (SELECT CZ_YB_1KG_SAME FROM `hr_comm_insentives`))/100
ELSE 0 END) AS CommAmt 
FROM (
SELECT hcc.cour_id,IF(hcc.Weight < 1001, 'KG','ADDKG') AS Service,IF(hcc.Station_id = hcc.dest_City_id, 'Local',
 IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone','Other Zone')) AS Zone,SUM(hcc.amount) amount 
 FROM hr_cash_consignments hcc WHERE hcc.Station_id='{StationID}' AND hcc.billing_date 
 BETWEEN '{tmpstartdt.ToString("yyyy-MM-dd")}' AND '{tmpenddt.ToString("yyyy-MM-dd")}' 
AND hcc.Shipment_id = '21' AND cour_id = '{((ImageButton)sender).CommandArgument.Split('|')[1]}'
 GROUP BY hcc.cour_id, Zone,Service ) AS xb GROUP BY xb.cour_id,xb.Zone,xb.Service

UNION ALL
-- LB2KG

SELECT *,'LB2KG' AS CommName

,(CASE 
WHEN Service = 'KG' AND Zone = 'Local' THEN 
(SELECT CZ_YB_2KG_LCL FROM `hr_comm_insentives`)
WHEN Service = 'KG' AND Zone = 'Other Zone' THEN
(SELECT CZ_YB_2KG_OTHER FROM `hr_comm_insentives`)
WHEN Service = 'KG' AND Zone = 'Same Zone' THEN
(SELECT CZ_YB_2KG_SAME FROM `hr_comm_insentives`)


WHEN Service = 'ADDKG' AND Zone = 'Local' THEN
(SELECT CZ_YB_A2KG_LCL FROM `hr_comm_insentives`)
WHEN Service = 'ADDKG' AND Zone = 'Other Zone' THEN
(SELECT CZ_YB_A2KG_OTHER FROM `hr_comm_insentives`)
WHEN Service = 'ADDKG' AND Zone = 'Same Zone' THEN
(SELECT CZ_YB_A2KG_SAME FROM `hr_comm_insentives`)
ELSE 0 END) AS Rate

,(CASE 
WHEN Service = 'KG' AND Zone = 'Local' THEN 
(amount * (SELECT CZ_YB_2KG_LCL FROM `hr_comm_insentives`))/100
WHEN Service = 'KG' AND Zone = 'Other Zone' THEN
(amount * (SELECT CZ_YB_2KG_OTHER FROM `hr_comm_insentives`))/100
WHEN Service = 'KG' AND Zone = 'Same Zone' THEN
(amount * (SELECT CZ_YB_2KG_SAME FROM `hr_comm_insentives`))/100



WHEN Service = 'ADDKG' AND Zone = 'Local' THEN
(amount * (SELECT CZ_YB_A2KG_LCL FROM `hr_comm_insentives`))/100
WHEN Service = 'ADDKG' AND Zone = 'Other Zone' THEN
(amount * (SELECT CZ_YB_A2KG_OTHER FROM `hr_comm_insentives`))/100
WHEN Service = 'ADDKG' AND Zone = 'Same Zone' THEN
(amount * (SELECT CZ_YB_A2KG_SAME FROM `hr_comm_insentives`))/100
ELSE 0 END) AS CommAmt 
FROM (


SELECT hcc.cour_id,IF(hcc.Weight < 2001, 'KG','ADDKG') AS Service,IF(hcc.Station_id = hcc.dest_City_id, 'Local', 
IF(hcc.Overnight_Zone = '{overnight_zone}', 'Same Zone','Other Zone')) AS Zone,SUM(hcc.amount) amount 
FROM hr_cash_consignments hcc WHERE hcc.Station_id='{StationID}' AND hcc.billing_date 
BETWEEN '{tmpstartdt.ToString("yyyy-MM-dd")}' AND '{tmpenddt.ToString("yyyy-MM-dd")}' 
 AND hcc.Shipment_id = '22'  AND cour_id = '{((ImageButton)sender).CommandArgument.Split('|')[1]}'
 GROUP BY hcc.cour_id, Zone,Service 
  ) AS xb GROUP BY xb.cour_id,xb.Zone,xb.Service

 UNION ALL
-- LB5KG

SELECT *,'LB5KG' AS CommName

,(CASE 
WHEN Service = 'KG' AND Zone = 'Local' THEN 
(SELECT CZ_YB_5KG_LCL FROM `hr_comm_insentives`)
WHEN Service = 'KG' AND Zone = 'Other Zone' THEN
(SELECT CZ_YB_5KG_OTHER FROM `hr_comm_insentives`)
WHEN Service = 'KG' AND Zone = 'Same Zone' THEN
(SELECT CZ_YB_5KG_SAME FROM `hr_comm_insentives`)


WHEN Service = 'ADDKG' AND Zone = 'Local' THEN
(SELECT CZ_YB_A5KG_LCL FROM `hr_comm_insentives`)
WHEN Service = 'ADDKG' AND Zone = 'Other Zone' THEN
(SELECT CZ_YB_A5KG_OTHER FROM `hr_comm_insentives`)
WHEN Service = 'ADDKG' AND Zone = 'Same Zone' THEN
(SELECT CZ_YB_A5KG_SAME FROM `hr_comm_insentives`)
ELSE 0 END) AS Rate

,(CASE 
WHEN Service = 'KG' AND Zone = 'Local' THEN 
(amount * (SELECT CZ_YB_5KG_LCL FROM `hr_comm_insentives`))/100
WHEN Service = 'KG' AND Zone = 'Other Zone' THEN
(amount * (SELECT CZ_YB_5KG_OTHER FROM `hr_comm_insentives`))/100
WHEN Service = 'KG' AND Zone = 'Same Zone' THEN
(amount * (SELECT CZ_YB_5KG_SAME FROM `hr_comm_insentives`))/100



WHEN Service = 'ADDKG' AND Zone = 'Local' THEN
(amount * (SELECT CZ_YB_A5KG_LCL FROM `hr_comm_insentives`))/100
WHEN Service = 'ADDKG' AND Zone = 'Other Zone' THEN
(amount * (SELECT CZ_YB_A5KG_OTHER FROM `hr_comm_insentives`))/100
WHEN Service = 'ADDKG' AND Zone = 'Same Zone' THEN
(amount * (SELECT CZ_YB_A5KG_SAME FROM `hr_comm_insentives`))/100
ELSE 0 END) AS CommAmt 
FROM (


SELECT hcc.cour_id,IF(hcc.Weight < 5001, 'KG','ADDKG') AS Service,IF(hcc.Station_id = hcc.dest_City_id, 'Local', 
IF(hcc.Overnight_Zone = '{overnight_zone}', 'Same Zone','Other Zone')) AS Zone,SUM(hcc.amount) amount FROM hr_cash_consignments hcc 
WHERE hcc.Station_id='{StationID}'
AND hcc.billing_date 
BETWEEN '{tmpstartdt.ToString("yyyy-MM-dd")}' AND '{tmpenddt.ToString("yyyy-MM-dd")}' 
AND cour_id = '{((ImageButton)sender).CommandArgument.Split('|')[1]}'
AND hcc.Shipment_id = '23' 
GROUP BY hcc.cour_id, Zone,Service 
  ) AS xb GROUP BY xb.cour_id,xb.Zone,xb.Service

UNION ALL
-- LB10KG

SELECT *,'LB10KG' AS CommName

,(CASE 
WHEN Service = 'KG' AND Zone = 'Local' THEN 
(SELECT CZ_YB_10KG_LCL FROM `hr_comm_insentives`)
WHEN Service = 'KG' AND Zone = 'Other Zone' THEN
(SELECT CZ_YB_10KG_OTHER FROM `hr_comm_insentives`)
WHEN Service = 'KG' AND Zone = 'Same Zone' THEN
(SELECT CZ_YB_10KG_SAME FROM `hr_comm_insentives`)


WHEN Service = 'ADDKG' AND Zone = 'Local' THEN
(SELECT CZ_YB_A10KG_LCL FROM `hr_comm_insentives`)
WHEN Service = 'ADDKG' AND Zone = 'Other Zone' THEN
(SELECT CZ_YB_A10KG_OTHER FROM `hr_comm_insentives`)
WHEN Service = 'ADDKG' AND Zone = 'Same Zone' THEN
(SELECT CZ_YB_A10KG_SAME FROM `hr_comm_insentives`)
ELSE 0 END) AS Rate

,(CASE 
WHEN Service = 'KG' AND Zone = 'Local' THEN 
(amount * (SELECT CZ_YB_10KG_LCL FROM `hr_comm_insentives`))/100
WHEN Service = 'KG' AND Zone = 'Other Zone' THEN
(amount * (SELECT CZ_YB_10KG_OTHER FROM `hr_comm_insentives`))/100
WHEN Service = 'KG' AND Zone = 'Same Zone' THEN
(amount * (SELECT CZ_YB_10KG_SAME FROM `hr_comm_insentives`))/100



WHEN Service = 'ADDKG' AND Zone = 'Local' THEN
(amount * (SELECT CZ_YB_A10KG_LCL FROM `hr_comm_insentives`))/100
WHEN Service = 'ADDKG' AND Zone = 'Other Zone' THEN
(amount * (SELECT CZ_YB_A10KG_OTHER FROM `hr_comm_insentives`))/100
WHEN Service = 'ADDKG' AND Zone = 'Same Zone' THEN
(amount * (SELECT CZ_YB_10KG_SAME FROM `hr_comm_insentives`))/100
ELSE 0 END) AS CommAmt 
FROM (


SELECT hcc.cour_id,IF(hcc.Weight < 10001, 'KG','ADDKG') AS Service,IF(hcc.Station_id = hcc.dest_City_id, 'Local', 
IF(hcc.Overnight_Zone = '{overnight_zone}', 'Same Zone','Other Zone')) AS Zone,SUM(hcc.amount) amount 
FROM hr_cash_consignments hcc WHERE hcc.Station_id='{StationID}' AND hcc.billing_date 
BETWEEN '{tmpstartdt.ToString("yyyy-MM-dd")}' AND '{tmpenddt.ToString("yyyy-MM-dd")}' 
AND cour_id = '{((ImageButton)sender).CommandArgument.Split('|')[1]}'
AND hcc.Shipment_id = '24' 
GROUP BY hcc.cour_id, Zone,Service 
  ) AS xb GROUP BY xb.cour_id,xb.Zone,xb.Service

UNION ALL
-- LB25KG

SELECT *,'LB25KG' AS CommName

,(CASE 
WHEN Service = 'KG' AND Zone = 'Local' THEN 
(SELECT CZ_YB_25KG_LCL FROM `hr_comm_insentives`)
WHEN Service = 'KG' AND Zone = 'Other Zone' THEN
(SELECT CZ_YB_25KG_OTHER FROM `hr_comm_insentives`)
WHEN Service = 'KG' AND Zone = 'Same Zone' THEN
(SELECT CZ_YB_25KG_SAME FROM `hr_comm_insentives`)


WHEN Service = 'ADDKG' AND Zone = 'Local' THEN
(SELECT CZ_YB_A25KG_LCL FROM `hr_comm_insentives`)
WHEN Service = 'ADDKG' AND Zone = 'Other Zone' THEN
(SELECT CZ_YB_A25KG_OTHER FROM `hr_comm_insentives`)
WHEN Service = 'ADDKG' AND Zone = 'Same Zone' THEN
(SELECT CZ_YB_A25KG_SAME FROM `hr_comm_insentives`)
ELSE 0 END) AS Rate

,(CASE 
WHEN Service = 'KG' AND Zone = 'Local' THEN 
(amount * (SELECT CZ_YB_25KG_LCL FROM `hr_comm_insentives`))/100
WHEN Service = 'KG' AND Zone = 'Other Zone' THEN
(amount * (SELECT CZ_YB_25KG_OTHER FROM `hr_comm_insentives`))/100
WHEN Service = 'KG' AND Zone = 'Same Zone' THEN
(amount * (SELECT CZ_YB_25KG_SAME FROM `hr_comm_insentives`))/100



WHEN Service = 'ADDKG' AND Zone = 'Local' THEN
(amount * (SELECT CZ_YB_A25KG_LCL FROM `hr_comm_insentives`))/100
WHEN Service = 'ADDKG' AND Zone = 'Other Zone' THEN
(amount * (SELECT CZ_YB_A25KG_OTHER FROM `hr_comm_insentives`))/100
WHEN Service = 'ADDKG' AND Zone = 'Same Zone' THEN
(amount * (SELECT CZ_YB_25KG_SAME FROM `hr_comm_insentives`))/100
ELSE 0 END) AS CommAmt 
FROM (


SELECT hcc.cour_id,IF(hcc.Weight < 25001, 'KG','ADDKG') AS Service,IF(hcc.Station_id = hcc.dest_City_id, 'Local', 
IF(hcc.Overnight_Zone = '{overnight_zone}', 'Same Zone','Other Zone')) AS Zone,SUM(hcc.amount) amount 
FROM hr_cash_consignments hcc 
WHERE hcc.Station_id='{StationID}'
AND hcc.billing_date 
BETWEEN '{tmpstartdt.ToString("yyyy-MM-dd")}' AND '{tmpenddt.ToString("yyyy-MM-dd")}' 
AND cour_id = '{((ImageButton)sender).CommandArgument.Split('|')[1]}'
AND hcc.Shipment_id = '25'
 GROUP BY hcc.cour_id, Zone,Service  
  ) AS xb GROUP BY xb.cour_id,xb.Zone,xb.Service

UNION ALL
-- Flayer

SELECT *,'Flayer' AS CommName

,(CASE 
WHEN Service = '500GM' AND Zone = 'Local' THEN 
(SELECT CZ_FL_500_LCL FROM `hr_comm_insentives`)
WHEN Service = '500GM' AND Zone = 'Other Zone' THEN
(SELECT CZ_FL_500_OTHER FROM `hr_comm_insentives`)
WHEN Service = '500GM' AND Zone = 'Same Zone' THEN
(SELECT CZ_FL_500_SAME FROM `hr_comm_insentives`)

WHEN Service = '1KG' AND Zone = 'Local' THEN 
(SELECT CZ_FL_KG_LCL FROM `hr_comm_insentives`)
WHEN Service = '1KG' AND Zone = 'Other Zone' THEN
(SELECT CZ_FL_KG_OTHER FROM `hr_comm_insentives`)
WHEN Service = '1KG' AND Zone = 'Same Zone' THEN
(SELECT CZ_FL_KG_SAME FROM `hr_comm_insentives`)


WHEN Service = 'ADDKG' AND Zone = 'Local' THEN
(SELECT CZ_FL_AKG_LCL FROM `hr_comm_insentives`)
WHEN Service = 'ADDKG' AND Zone = 'Other Zone' THEN
(SELECT CZ_FL_AKG_OTHER FROM `hr_comm_insentives`)
WHEN Service = 'ADDKG' AND Zone = 'Same Zone' THEN
(SELECT CZ_FL_AKG_SAME FROM `hr_comm_insentives`)
ELSE 0 END) AS Rate

,(CASE 
WHEN Service = '500GM' AND Zone = 'Local' THEN 
(amount * (SELECT CZ_FL_500_LCL FROM `hr_comm_insentives`))/100
WHEN Service = '500GM' AND Zone = 'Other Zone' THEN
(amount * (SELECT CZ_FL_500_OTHER FROM `hr_comm_insentives`))/100
WHEN Service = '500GM' AND Zone = 'Same Zone' THEN
(amount * (SELECT CZ_FL_500_SAME FROM `hr_comm_insentives`))/100

WHEN Service = '1KG' AND Zone = 'Local' THEN 
(amount * (SELECT CZ_FL_KG_LCL FROM `hr_comm_insentives`))/100
WHEN Service = '1KG' AND Zone = 'Other Zone' THEN
(amount * (SELECT CZ_FL_KG_OTHER FROM `hr_comm_insentives`))/100
WHEN Service = '1KG' AND Zone = 'Same Zone' THEN
(amount * (SELECT CZ_FL_KG_SAME FROM `hr_comm_insentives`))/100

WHEN Service = 'ADDKG' AND Zone = 'Local' THEN
(amount * (SELECT CZ_FL_AKG_LCL FROM `hr_comm_insentives`))/100
WHEN Service = 'ADDKG' AND Zone = 'Other Zone' THEN
(amount * (SELECT CZ_FL_AKG_OTHER FROM `hr_comm_insentives`))/100
WHEN Service = 'ADDKG' AND Zone = 'Same Zone' THEN
(amount * (SELECT CZ_FL_AKG_SAME FROM `hr_comm_insentives`))/100
ELSE 0 END) AS CommAmt 
FROM (


SELECT hcc.cour_id,IF(hcc.Weight < 501, '500GM', IF(hcc.Weight > 500 AND hcc.Weight < 1001, '1KG', 'ADDKG')) AS Service,
IF(hcc.Station_id = hcc.dest_City_id, 'Local', IF(hcc.Overnight_Zone = '{overnight_zone}', 'Same Zone','Other Zone')) AS Zone,
SUM(hcc.amount) amount FROM hr_cash_consignments hcc WHERE hcc.Station_id='{StationID}' AND hcc.billing_date 
BETWEEN '{tmpstartdt.ToString("yyyy-MM-dd")}' AND '{tmpenddt.ToString("yyyy-MM-dd")}' 
AND cour_id = '{((ImageButton)sender).CommandArgument.Split('|')[1]}'
AND hcc.Shipment_id='20'
 GROUP BY hcc.cour_id, Zone,Service
 
  ) AS xb GROUP BY xb.cour_id,xb.Zone,xb.Service

UNION ALL
-- Economy

SELECT *,'Economy' AS CommName

,(CASE 
WHEN Service = 'KG'  THEN 
(SELECT CZ_EC_5KG_ALL FROM `hr_comm_insentives`)


WHEN Service = 'ADDKG'  THEN 
(SELECT CZ_EC_AKG_ALL FROM `hr_comm_insentives`)


ELSE 0 END) AS Rate

,(CASE 


WHEN Service = 'KG'  THEN 
(amount * (SELECT CZ_EC_5KG_ALL FROM `hr_comm_insentives`))/100


WHEN Service = 'ADDKG'  THEN
(amount * (SELECT CZ_EC_AKG_ALL FROM `hr_comm_insentives`))/100
ELSE 0 END) AS CommAmt 
FROM (


  
  SELECT hcc.cour_id,IF(hcc.Weight < 5001, 'KG', 'ADDKG') AS Service,IF(hcc.Station_id = hcc.dest_City_id, 'Local',
   IF(hcc.Overnight_Zone = '{overnight_zone}', 'Same Zone','Other Zone')) AS Zone,SUM(hcc.amount) amount 
   FROM hr_cash_consignments hcc WHERE hcc.Station_id='{StationID}' AND hcc.billing_date 
BETWEEN '{tmpstartdt.ToString("yyyy-MM-dd")}' AND '{tmpenddt.ToString("yyyy-MM-dd")}' 
AND cour_id = '{((ImageButton)sender).CommandArgument.Split('|')[1]}'
   AND hcc.Shipment_id='2' GROUP BY hcc.cour_id, Zone,Service 
 
  ) AS xb GROUP BY xb.cour_id,xb.Zone,xb.Service

UNION ALL
-- OVERLAND

SELECT *,'OVERLAND'  AS CommName

,(CASE 
WHEN Service = 'KG' AND Zone = 'A'  THEN 
(SELECT CZ_OL_ZONEA FROM `hr_comm_insentives`)
WHEN Service = 'KG' AND Zone = 'B' THEN
(SELECT CZ_OL_ZONEB FROM `hr_comm_insentives`)


WHEN Service = 'ADDKG' AND Zone = 'A' THEN 
(SELECT CZ_OL_ZONEA FROM `hr_comm_insentives`)
WHEN Service = 'ADDKG' AND Zone = 'B' THEN 
(SELECT CZ_OL_ZONEB FROM `hr_comm_insentives`)

ELSE 0 END) AS Rate

,(CASE 


WHEN Service = 'KG' AND Zone = 'A'  THEN 
(amount * (SELECT CZ_OL_ZONEA FROM `hr_comm_insentives`))/100
WHEN Service = 'KG' AND Zone = 'B'  THEN 
(amount * (SELECT CZ_OL_ZONEA FROM `hr_comm_insentives`))/100

WHEN Service = 'ADDKG' AND Zone = 'A' THEN
(amount * (SELECT CZ_OL_ZONEA FROM `hr_comm_insentives`))/100
WHEN Service = 'ADDKG' AND Zone = 'B' THEN
(amount * (SELECT CZ_OL_ZONEB FROM `hr_comm_insentives`))/100
ELSE 0 END) AS CommAmt 
FROM (


  
  SELECT hcc.cour_id,IF(hcc.Weight < 10001, 'KG', 'ADDKG') AS Service,hcc.Overland_Zone zone,SUM(hcc.amount) amount 
  FROM hr_cash_consignments hcc WHERE hcc.Station_id='{StationID}' AND hcc.billing_date 
BETWEEN '{tmpstartdt.ToString("yyyy-MM-dd")}' AND '{tmpenddt.ToString("yyyy-MM-dd")}' 
AND cour_id = '{((ImageButton)sender).CommandArgument.Split('|')[1]}'
AND hcc.Shipment_id IN ('3','8') 
  GROUP BY hcc.cour_id, Zone,Service
 
  ) AS xb GROUP BY xb.cour_id,xb.Zone,xb.Service

UNION ALL
-- PREPAID

SELECT *,'PREPAID'  AS CommName

,(CASE 
WHEN Service = '250GM' AND Zone = 'Outstation'  THEN 
(SELECT CZ_PP_250_OTHER FROM `hr_comm_insentives`)



WHEN Service = '500GM' AND Zone = 'Local' THEN 
(SELECT CZ_PP_500_LCL FROM `hr_comm_insentives`)
WHEN Service = '500GM' AND Zone = 'Outstation' THEN 
(SELECT CZ_PP_500_OTHER FROM `hr_comm_insentives`)

ELSE 0 END) AS Rate

,(CASE 


WHEN Service = '250GM' AND Zone = 'Outstation'  THEN 
(amount * (SELECT CZ_PP_250_OTHER FROM `hr_comm_insentives`))/100


WHEN Service = '500GM' AND Zone = 'Local' THEN
(amount * (SELECT CZ_PP_500_LCL FROM `hr_comm_insentives`))/100
WHEN Service = '500GM' AND Zone = 'Outstation' THEN
(amount * (SELECT CZ_PP_500_OTHER FROM `hr_comm_insentives`))/100
ELSE 0 END) AS CommAmt 
FROM (


  
  SELECT hcc.cour_id,IF(hcc.Weight < 251, '250GM', '500GM') AS Service, IF(hcc.Station_id = hcc.dest_City_id, 'Local','Outstation') AS Zone,
  SUM(hcc.amount) amount FROM hr_cash_consignments hcc WHERE hcc.Station_id='{StationID}' AND hcc.billing_date 
BETWEEN '{tmpstartdt.ToString("yyyy-MM-dd")}' AND '{tmpenddt.ToString("yyyy-MM-dd")}' 
AND cour_id = '{((ImageButton)sender).CommandArgument.Split('|')[1]}'
  AND hcc.Shipment_id ='26' 
  GROUP BY hcc.cour_id, Zone,Service
 
  ) AS xb GROUP BY xb.cour_id,xb.Zone,xb.Service

UNION  ALL
-- LOVELINE

SELECT xb.cour_id,'' AS Service,'' AS Zone, xb.Amount,'GIFTWIFT'  AS CommName

-- ,(SELECT CZ_LL_ALL FROM `hr_comm_insentives`) 
,(CASE 
WHEN (amount * (SELECT CZ_LL_ALL FROM `hr_comm_insentives`))/100 >  (SELECT CZ_LL_ALL_FIX FROM `hr_comm_insentives`)  THEN 
(SELECT CZ_LL_ALL FROM `hr_comm_insentives`)
ELSE (SELECT CZ_LL_ALL_FIX FROM `hr_comm_insentives`) END) AS Rate

,(CASE 
WHEN (amount * (SELECT CZ_LL_ALL FROM `hr_comm_insentives`))/100 >  (SELECT CZ_LL_ALL_FIX FROM `hr_comm_insentives`)  THEN 
(amount * (SELECT CZ_LL_ALL FROM `hr_comm_insentives`))/100
ELSE (SELECT CZ_LL_ALL_FIX FROM `hr_comm_insentives`) END) AS CommAmt 
FROM (

SELECT  hcc.cour_id,hcc.amount FROM hr_cash_consignments hcc

 WHERE hcc.Station_id='{StationID}' AND hcc.billing_date 
BETWEEN '{tmpstartdt.ToString("yyyy-MM-dd")}' AND '{tmpenddt.ToString("yyyy-MM-dd")}' 
AND cour_id = '{((ImageButton)sender).CommandArgument.Split('|')[1]}'
  AND hcc.Shipment_id ='4'

 
  ) AS xb 

  UNION  ALL
-- INTERNATIONAL

SELECT xb.cour_id,xb.Service,xb.cn_numbers AS CNNO, xb.Amount,'INTERNATIONAL'  AS CommName

-- ,(SELECT CZ_LL_ALL FROM `hr_comm_insentives`) 
,(CASE 
WHEN (amount * (SELECT CZ_INT_ALL FROM `hr_comm_insentives`))/100 >  (SELECT CZ_INT_ALL_FIX FROM `hr_comm_insentives`)  THEN 
(SELECT CZ_INT_ALL FROM `hr_comm_insentives`)
ELSE (SELECT CZ_INT_ALL_FIX FROM `hr_comm_insentives`) END) AS Rate

,SUM((CASE 
WHEN (amount * (SELECT CZ_INT_ALL FROM `hr_comm_insentives`))/100 >  (SELECT CZ_INT_ALL_FIX FROM `hr_comm_insentives`)  THEN 
(amount * (SELECT CZ_INT_ALL FROM `hr_comm_insentives`))/100
ELSE (SELECT CZ_INT_ALL_FIX FROM `hr_comm_insentives`) END)) AS CommAmt 
FROM (

  SELECT hcc.cour_id,IF(hcc.Weight < 501, '500GM', IF(hcc.Weight > 500 AND hcc.Weight < 1001, '1KG', 'ADDKG')) 
  AS Service,hcc.cn_number AS cn_numbers,hcc.amount amount FROM hr_cash_consignments hcc 
  WHERE hcc.Station_id='{StationID}'  AND hcc.billing_date 
BETWEEN '{tmpstartdt.ToString("yyyy-MM-dd")}' AND '{tmpenddt.ToString("yyyy-MM-dd")}' 
AND cour_id = '{((ImageButton)sender).CommandArgument.Split('|')[1]}'
  AND hcc.Shipment_id IN ('6','7','30','31')
  ) AS xb GROUP BY xb.cour_id,xb.cn_numbers,xb.Service

UNION ALL
  -- Mofa Office to Office
  SELECT *,'MOFA OFFICE TO OFFICE' AS CommName
,(SELECT MofaOTO FROM `hr_comm_insentives`) AS Rate
,(amount * (SELECT MofaOTO FROM `hr_comm_insentives`))/100 AS CommAmt 
FROM (
 SELECT hcc.cour_id,'' AS Service,IF(hcc.Station_id = hcc.dest_City_id, 'Local', 
IF(hcc.Overnight_Zone = '{overnight_zone}', 'Same Zone','Other Zone')) AS Zone,SUM(hcc.amount) 
amount FROM hr_cash_consignments hcc WHERE hcc.Station_id='{StationID}'AND hcc.billing_date 
BETWEEN '{tmpstartdt.ToString("yyyy-MM-dd")}' AND '{tmpenddt.ToString("yyyy-MM-dd")}' 
AND cour_id = '{((ImageButton)sender).CommandArgument.Split('|')[1]}'
AND hcc.Shipment_id =27 GROUP BY hcc.cour_id, Zone 
  ) AS xb GROUP BY xb.cour_id,xb.Zone
  
    UNION ALL
  -- Mofa Office to DoorStep
  SELECT *,'MOFA OFFICE TO DOORSTEP' AS CommName
,(SELECT MofaOTO FROM `hr_comm_insentives`) AS Rate
,(amount * (SELECT MofaOTO FROM `hr_comm_insentives`))/100 AS CommAmt 
FROM (
 -- Mofa Office to DoorStep
SELECT hcc.cour_id,'' AS Service,IF(hcc.Station_id = hcc.dest_City_id, 'Local', 
IF(hcc.Overnight_Zone = '{overnight_zone}', 'Same Zone','Other Zone')) AS Zone,SUM(hcc.amount) 
amount FROM hr_cash_consignments hcc WHERE hcc.Station_id='{StationID}' AND hcc.billing_date 
BETWEEN '{tmpstartdt.ToString("yyyy-MM-dd")}' AND '{tmpenddt.ToString("yyyy-MM-dd")}' 
AND cour_id = '{((ImageButton)sender).CommandArgument.Split('|')[1]}'
AND hcc.Shipment_id =28 GROUP BY hcc.cour_id, Zone 
  ) AS xb GROUP BY xb.cour_id,xb.Zone

";


            using (var con = DAL.GetConnection())
            {
                DataTable dtCashIncentive = DAL.ExecuteDataTable(con, CommandType.Text, cashCom);
            if (dtCashIncentive!=null && dtCashIncentive.Rows.Count>0)
            {
                dgvCashIncentiveChild.DataSource = dtCashIncentive;
                dgvCashIncentiveChild.DataBind();

                decimal total = dtCashIncentive.AsEnumerable().Sum(row => row.Field<decimal>("CommAmt"));
                dgvCashIncentiveChild.FooterRow.Cells[5].Text = "Total";
                dgvCashIncentiveChild.FooterRow.Cells[5].HorizontalAlign = HorizontalAlign.Left;
                dgvCashIncentiveChild.FooterRow.Cells[6].Text = total.ToString("N2");
                dgvCashIncentiveChild.FooterRow.Cells[6].Font.Bold=true;

                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "none",
  "<script>$('#myModal').modal('show');</script>", false);

            }
            else
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "none",
   "<script>$('#InfoModal').modal('show');</script>", false);
            }

            }
        //}
        //else
        //{
            
        //}

       

       

    }
    private void BindParentDept()
    {
        using (var con = DAL.GetConnection())
        {

            var ParentDeptList = DAL.ExecuteDataTable(con, CommandType.Text, " SELECT PDID, PDName FROM hr_parentdepartment ");

            DataRow row = ParentDeptList.NewRow();

            row[1] = "All";
            row[0] = "0";
            ParentDeptList.Rows.InsertAt(row, 0);

            ddlPDept.DataTextField = "PDName";
            ddlPDept.DataValueField = "PDID";
            ddlPDept.DataSource = ParentDeptList;
            ddlPDept.DataBind();


        }
    }
    private void BindSubDept()
    {
        using (var con = DAL.GetConnection())
        {

            var SubDeptList = LCS.GetSubDepartmentsByID(con, Convert.ToInt32(ddlPDept.SelectedValue.Trim()), true);


            ddlDepartments.DataTextField = "FullName";
            ddlDepartments.DataValueField = "SDID";
            ddlDepartments.DataSource = SubDeptList;
            ddlDepartments.DataBind();


        }
    }


    protected void ddlPDept_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindSubDept();
    }
}

class OLECommission
{
    public int GlLocationId { get; set; }
    public decimal oleCommission { get; set; }
    public int RateID { get; set; }
    public string CourierID { get; set; }
    public string Emp_No { get; set; }
}

public class OLEEmpList
{
    public string CityId { get; set; }
    public int LocationId { get; set; }
    public string LocationName { get; set; }
    public string Emp_no { get; set; }
    public string EmpName { get; set; }
    public int WD { get; set; }
    public bool IsEligible { get; set; }
    public string Courier_Dept { get; set; }
    public string DeptCode { get; set; }

    public decimal OLEDispatchProperAmount { get; set; }
    public decimal OLETransitDispatchAmount { get; set; }
    public decimal OLEDeliveryOPSAmount { get; set; }
    public string Cour_id { get; set; }
  /*  public decimal DOM_CREDIT { get; set; }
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
    public decimal YB25KG { get; set; }
    public decimal FLAYER { get; set; }
    public decimal DETAIN { get; set; }
    public decimal OVERLAND { get; set; }
    public decimal PREPAID { get; set; }
    public decimal LOVELINE { get; set; }
    public decimal INTL_CASH { get; set; }
    public decimal MOFA_OTO { get; set; }
    public decimal MOFA_OTD { get; set; }
    public decimal OLE_Credit_Booking { get; set; }*/
    public decimal OLE_Delivery { get; set; }
    public decimal Adjustment { get; set; }
    public int CommissionId { get; set; }


}