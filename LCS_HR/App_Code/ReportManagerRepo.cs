using Dapper;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

/// <summary>
/// Summary description for ReportManagerRepo
/// </summary>
public class ReportManagerRepo
{

    int startday = Convert.ToInt32(ConfigurationManager.AppSettings["CommissionStartDay"].ToString());
    int endday = Convert.ToInt32(ConfigurationManager.AppSettings["CommissionEndDay"].ToString());
    int monthDiff = Convert.ToInt32(ConfigurationManager.AppSettings["CommissionStartDiff"].ToString());

    public enum EReportName
    {
        EmployeeInformation = 411,
        EmployeePayDetails = 412,
        EmployeeLoanDetails = 414,
        EmployeeAttendance = 416,
        EmployeeAttendenceSummary = 418,
        EmployeeRouteDetail = 419,
        EmployeeSalaryOverview = 4111,
        EmployeesList = 4114,
        EmployeeInformationSummary = 4115,
        NewJoiningMonthWise = 4120,
        LoanView = 4121,
        EmployeeListRoutecode = 4124,
        LateDeduction = 4125,
        AllowanceReport = 4126,
        DeductionReport = 4127,
        EmployeeLeavesStatusReport = 4128,
        HUMLeopAttendanceReport = 4129,
        HUMLeopAttendanceRatio = 4130,
        PaySlipsPrint = 421,
        AdvanceSalaryVouchers = 422,
        SalarySummary = 423,
        SalariesInBanks = 424,
        SalaryTracking = 425,
        SalariesDetail = 426,
        SalariesSummaryAccounts = 427,
        CommissionDetail = 428,
        PaySlipView = 429,
        LoanDetail = 4210,
        AdvanceSalaryDetail = 4211,
        DeductionDetail = 4212,
        GratuityReport = 4213,
        Basic_Salary_Comparison = 4214,
        Commission_Comparison_Report = 4215,
        Salary_Comparison_Report = 4216,
        Salary_In_Wallet = 4217,
        EmployeeCommissionDetail = 4218,
        ReportManager = 431,
        FuelCardDetail=4132,
        FuelDetail=4131,
        CodDetail=4220,
        ConsignmentDetail= 4219

    }

    public  ReportParams ReportParams { get; set; }

    public ReportManagerRepo(ReportParams reportsParams)
    {
        ReportParams = reportsParams;
    }
    protected string ConvertToDBFormate(string date)
    {
        string[] dateSplit = date.Split('/');
        return dateSplit[2] + "-" + dateSplit[1] + "-" + dateSplit[0];
    }
    protected string ConvertToOnlyMY(string date)
    {
        string[] dateSplit = date.Split('-');
        return dateSplit[2] + "-" + dateSplit[1].TrimStart(new Char[] { '0' }) + "-01";
    }
    protected int FindYear(string date)
    {
        string[] dateSplit = date.Split('-');
        return Convert.ToInt32(dateSplit[0]);
    }
    protected int FindMonthNo(string date)
    {
        string[] dateSplit = date.Split('-');
        return Convert.ToInt32(dateSplit[1].TrimStart(new Char[] { '0' }));
    }
    public async  Task<List<dynamic>> GetAllownceReport()
    {
        string sqlQuery1 = string.Format($@"SELECT
rz.`FullName` AS Zone,
City.`FullName` AS CityName,
e.emp_no As EmpNo,
emp.name Emp_Name,
pd.`PDName` AS Dept,
sd.`FullName` AS Sub_Dept,
MONTHNAME(STR_TO_DATE(e.Month,'%m')) AS Month,
e.Year,
et.Extratype,
e.Value,
e.Comments
FROM
hr_employeeextras e
INNER JOIN hr_employeepersonaldetail emp ON e.emp_no = emp.emp_no
INNER JOIN lcs_user_location lul ON lul.city_code = emp.P_CITY_CODE
INNER JOIN hr_employeedepartmentdetails deptDet  ON deptDet.emp_no = emp.emp_no AND deptDet.`ToDate` IS NULL
INNER JOIN `hr_subdepartment` sd ON deptDet.DeptCode = sd.`SDID`
INNER JOIN `hr_parentdepartment` pd ON pd.`PDID` = sd.`ParentID`
INNER JOIN hr_city City ON emp.`P_CITY_CODE` = City.Code
INNER JOIN `hr_extratype` et ON et.`ETId` = e.`Extra_type`
INNER JOIN `hr_regionalzones` rz ON rz.`Code` = City.`RZoneCode`
LEFT JOIN `hr_employeedivisiondetails` dd ON dd.`Emp_No` = emp.`emp_no` AND dd.`ToDate` IS NULL
LEFT JOIN `lcs_setup`.`divisions` d ON d.`DivisionID` = dd.`Divisionid`
LEFT JOIN `lcs_setup`.`businessunit` bud ON bud.`BUID` =pd.`BUID`
WHERE lul.userid = '{StateHelper.userid}'  AND e.`Year` = {ReportParams.Year} AND e.`Month` = {ReportParams.Month} ");

        if (!string.IsNullOrEmpty(ReportParams.empNO))
        {

            sqlQuery1 += " AND emp.`emp_no` =  '" + ReportParams.empNO + "' ";
        }

        else
        {

        if (!string.IsNullOrEmpty(ReportParams.ZoneID) && ReportParams.ZoneID != "0")
        {

            sqlQuery1 += " AND rz.`Code` = '" + ReportParams.ZoneID + "' ";
        }
        if (!string.IsNullOrEmpty(ReportParams.CityID) && ReportParams.CityID != "0")
        {
            sqlQuery1 += "  AND City.Code='" + ReportParams.CityID + "'";

        }
        else
        {
            sqlQuery1 += "  AND City.Code in (SELECT city_code FROM `lcs_user_location` WHERE Userid = '" + StateHelper.userid + "')";
        }

        if (ReportParams.DivisionID != 0)
        {

            sqlQuery1 += " AND d.`DivisionID` =  " + ReportParams.DivisionID + " ";
        }
        if (ReportParams.BUID != 0)
        {

            sqlQuery1 += " AND bud.`BUID` =  " + ReportParams.BUID + " ";
        }
        if (ReportParams.DeptID != 0)
        {

            sqlQuery1 += " AND pd.`PDID` =  " + ReportParams.DeptID + " ";
        }
        if (ReportParams.SubDeptID != 0)
        {

            sqlQuery1 += " AND sd.`SDID` =  " + ReportParams.SubDeptID + " ";
        }
        }
        if (ReportParams.ExtraTypeId != 0)
        {

            sqlQuery1 += " AND e.`Extra_type` =  " + ReportParams.ExtraTypeId + " ";
        }

       
       
        sqlQuery1 += " ORDER BY e.`emp_no` ASC;";
        using (MySqlConnection con = DAL.GetConnection())
        {
            var rs1 = await con.QueryAsync<dynamic>(sqlQuery1);
            await con.CloseAsync();
            return rs1.ToList();
        }
    }

   

public async Task<List<dynamic>> GetDeductionReport()
    {
        string sqlQuery1 = string.Format($@"SELECT 
rz.`FullName` AS Zone
,City.`FullName` AS CityName
,sd.`FullName` AS Sub_DeptName
,fine.code AS EmpNo
,emp.`NAME` AS Employee
,pt.`PenaltyType` AS `Type`
,DATE_FORMAT(FineDate,'%Y-%m-%d') AS FineDate
,amount
,fine.`Remarks`
FROM hr_penalty_fine fine 
INNER JOIN hr_employeepersonaldetail emp ON fine.`code` = emp.emp_no
INNER JOIN hr_city City ON fine.`city_id` = City.Code 
INNER JOIN `hr_penaltytype` pt ON pt.PTID = fine.Type
INNER JOIN `hr_regionalzones` rz ON rz.`Code` = City.`RZoneCode`
INNER JOIN hr_employeedepartmentdetails deptDet  ON deptDet.emp_no = emp.emp_no AND deptDet.`ToDate` IS NULL
INNER JOIN `hr_subdepartment` sd ON deptDet.DeptCode = sd.`SDID`
INNER JOIN `hr_parentdepartment` pd ON pd.`PDID` = sd.`ParentID`
LEFT JOIN `hr_employeedivisiondetails` dd ON dd.`Emp_No` = fine.`code` AND dd.`ToDate` IS NULL
-- left JOIN `lcs_setup`.`divisions` d ON d.`DivisionID` = dd.`Divisionid`
-- LEFT JOIN `hr_empbunitdetails` bud ON bud.`Emp_No` = fine.`code` AND bud.`ToDate` IS NULL
 -- left JOIN `lcs_setup`.`businessunit` bu ON bu.`BUID` = bud.`BusinessUnitId`
WHERE YEAR(FineDate) =  {ReportParams.Year} AND  MONTH(FineDate) = {ReportParams.Month} ");

        if (!string.IsNullOrEmpty(ReportParams.empNO))
        {

            sqlQuery1 += " AND fine.`code` =  '" + ReportParams.empNO + "' ";
        }

        else
        { 
        
        
        

        if (!string.IsNullOrEmpty(ReportParams.ZoneID) && ReportParams.ZoneID != "0")
        {

            sqlQuery1 += " AND rz.`Code` = '" + ReportParams.ZoneID + "' ";
        }
        if (!string.IsNullOrEmpty(ReportParams.CityID) && ReportParams.CityID != "0")
        {
            sqlQuery1 += "  AND City.Code='" + ReportParams.CityID + "'";

        }
        else
        {
            sqlQuery1 += "  AND City.Code in (SELECT city_code FROM `lcs_user_location` WHERE Userid = '" + StateHelper.userid + "')";
        }

        if (ReportParams.DivisionID != 0)
        {

            sqlQuery1 += " AND dd.`DivisionID` =  " + ReportParams.DivisionID + " ";
        }
        if (ReportParams.BUID != 0)
        {

            sqlQuery1 += " AND bud.`BusinessUnitId` =  " + ReportParams.BUID + " ";
        }
        if (ReportParams.DeptID != 0)
        {

            sqlQuery1 += " AND pd.`PDID` =  " + ReportParams.DeptID + " ";
        }
        if (ReportParams.SubDeptID != 0)
        {

            sqlQuery1 += " AND sd.`SDID` =  " + ReportParams.SubDeptID + " ";
        }
        }
        if (ReportParams.ExtraTypeId != 0)
        {

            sqlQuery1 += " AND fine.`Type` =  " + ReportParams.ExtraTypeId + " ";
        }
       
        sqlQuery1 += " ORDER BY FineDate,fine.code DESC;";

        using (MySqlConnection con = DAL.GetConnection())
        {
            var rs1 = await con.QueryAsync<dynamic>(sqlQuery1);
            await con.CloseAsync();
            return rs1.ToList();
        }
    }
    public async Task<List<dynamic>> GetCommissionDetailReport()
    {
        int days = DateTime.DaysInMonth(ReportParams.Year, ReportParams.Month);
       
        string sqlQuery1 = string.Format($@"SELECT
di.`Name` AS Division,
ec.FullName AS City,
l.LocationName AS `Location`,
-- a.emp_glcode AS `EmpGLCode`,
GROUP_CONCAT(DISTINCT cp.`Cour_id`) AS `CourIds`,
IF(d.Courier_Dept='Y',a.EMP_NO,'') AS SSCode,
IF(d.Courier_Dept='N',a.EMP_NO,'') AS `Employee_No`,
-- a.EMP_NO AS `Employee_No`,
DATE_FORMAT(a.APPOINT_DATE,'%Y-%m-%d') AS `AppointDate`,
DATE_FORMAT(a.LEFT_DATE,'%Y-%m-%d') AS `LeftDate`,
a.EMP_STATUS AS `Status`,
a.NAME AS `Name`,
a.F_NAME AS `FatherName`,
pd.`PDName` AS Department,
d.FullName AS Sub_Depart,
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
SUM(cp.OLE_Delivery_OPS) AS `OverlandArival`,
SUM(IFNULL(cp.MOFA_OTO,0.00)+IFNULL(cp.MOFA_OTD,0.00)) AS MOFA,
(({days} - (att.`Sundays`) +att.`adjustmentAbsent`) -att.`Absents`) AS WD
, IFNULL((SELECT adj.Amount  FROM hr_empcommadjdtl adj WHERE adj.YEAR = cp.Year AND adj.MONTH = cp.Month AND adj.Emp_No = a.EMP_NO LIMIT 1),0) AS Adjustment



FROM hr_commissionprocess cp
INNER JOIN lcs_hr.hr_employeepersonaldetail a ON a.EMP_NO = cp.emp_no
LEFT JOIN lcs_hr.hr_employeedepartmentdetails ed ON a.EMP_NO = ed.Emp_No AND ed.ToDate IS NULL
  LEFT JOIN lcs_hr.`hr_subdepartment` d ON ed.DeptCode = d.`SDID`
  LEFT JOIN lcs_hr.`hr_parentdepartment` pd ON pd.`PDID`=d.`ParentID`
LEFT JOIN lcs_hr.hr_employeejobdetails jd ON a.EMP_NO = jd.Emp_No AND jd.EffectiveTo IS NULL
  LEFT JOIN lcs_hr.hr_jobs j ON jd.JobCode = j.Code
LEFT JOIN lcs_hr.hr_employeelocationdetails el ON a.EMP_NO = el.Emp_No AND el.ToDate IS NULL
  LEFT JOIN lcs_setup.locations l ON el.LocationId = l.LocationID
LEFT JOIN lcs_hr.hr_city ec ON a.P_CITY_CODE = ec.Code
LEFT JOIN lcs_hr.hr_employeedivisiondetails edi ON a.EMP_NO = edi.Emp_No AND edi.ToDate IS NULL
  LEFT JOIN lcs_setup.divisions di ON di.DivisionID = edi.Divisionid
LEFT JOIN `hr_employeeattendanceprocess` att ON att.`emp_no` = cp.EMP_NO AND att.YEAR = {ReportParams.Year} AND att.MONTH = {ReportParams.Month}
INNER JOIN `hr_regionalzones` rz ON rz.`Code` = ec.`RZoneCode`
WHERE
-- a.P_CITY_CODE IN(@cityID) AND
cp.Month = {ReportParams.Month} AND cp.Year = {ReportParams.Year}
AND(cp.DOM_CREDIT + cp.LOCAL_CREDIT + cp.LOCAL_DLD + cp.DomesticDelivery + cp.INTL_CREDIT + cp.COD + cp.OVERNIGHT + cp.YB1KG + cp.YB2KG + cp.YB5KG + cp.YB10KG + cp.YB25KG + cp.FLAYER + cp.DETAIN + cp.OVERLAND + cp.PREPAID + cp.LOVELINE + cp.INTL_CASH + cp.OLE_Credit_Booking + cp.OLE_Dispatch_Proper + cp.OLE_Transit_Dispatch + cp.OLE_Delivery_OPS + cp.OLE_Delivery + cp.`MOFA_OTD` + cp.`MOFA_OTO`) <> 0

 ");


        if (!string.IsNullOrEmpty(ReportParams.ZoneID) && ReportParams.ZoneID != "0")
        {

            sqlQuery1 += " AND rz.`Code` = '" + ReportParams.ZoneID + "' ";
        }
        if (!string.IsNullOrEmpty(ReportParams.CityID) && ReportParams.CityID != "0")
        {
            sqlQuery1 += "  AND ec.Code='" + ReportParams.CityID + "'";

        }
        else
        {
            sqlQuery1 += "  AND ec.Code in (SELECT city_code FROM `lcs_user_location` WHERE Userid = '" + StateHelper.userid + "')";
        }

      
        if (ReportParams.DeptID != 0)
        {

            sqlQuery1 += " AND pd.`PDID` =  " + ReportParams.DeptID + " ";
        }
        if (ReportParams.SubDeptID != 0)
        {

            sqlQuery1 += " AND d.`SDID` =  " + ReportParams.SubDeptID + " ";
        }
       
        sqlQuery1 += " GROUP BY cp.EMP_NO;";

        using (MySqlConnection con = DAL.GetConnection())
        {
            var rs1 = await con.QueryAsync<dynamic>(sqlQuery1);
            await con.CloseAsync();
            return rs1.ToList();
        }
    }
    public async Task<List<dynamic>> GetAdvanceSalaryReport()
    {
        string sqlQuery1 = string.Format($@"SELECT 
rz.`FullName` AS Zone
,c.`FullName` AS City
,IFNULL(d.`Description`,'') AS BussinessUnit
,IFNULL(bu.`Name`,'') AS Division
,has.emp_no AS EmpNo
,GetRouteCodeWithName(has.emp_no) NAME
,IFNULL(hd.FullName,'') Department
, CONCAT(MONTHNAME(STR_TO_DATE(has.`Month`, '%m')),'-',has.`Year`) AS Month_Year
, has.Amount Advance_salary
 ,IFNULL((SELECT hsh.Advance  FROM hr_salaryprocessed_hdr hsh WHERE hsh.SalaryYear=2021 AND hsh.SalaryMonth=1 AND hsh.Emp_No=has.emp_no),0) Deduction
  FROM hr_advance_salary has
INNER JOIN hr_employeepersonaldetail emp ON has.emp_no = emp.emp_no
LEFT JOIN hr_employeedepartmentdetails he ON has.emp_no = he.Emp_No AND he.ToDate IS NULL
LEFT JOIN `hr_subdepartment` hd ON he.DeptCode = hd.SDID
INNER JOIN hr_city c ON emp.`P_CITY_CODE` = c.Code
INNER JOIN `hr_regionalzones` rz ON rz.`Code` = c.`RZoneCode`
LEFT JOIN `hr_employeedivisiondetails` dd ON dd.`Emp_No` = emp.`emp_no` AND dd.`ToDate` IS NULL
LEFT JOIN `lcs_setup`.`divisions` d ON d.`DivisionID` = dd.`Divisionid`
LEFT JOIN lcs_hr.`hr_parentdepartment` pd ON pd.`PDID` = hd.`ParentID`
LEFT JOIN `lcs_setup`.`businessunit` bu ON bu.`BUID` = pd.`BUID`
WHERE  has.status='A' AND has.Year =  {ReportParams.Year} AND  has.Month = {ReportParams.Month} ");

        if (!string.IsNullOrEmpty(ReportParams.empNO))
        {

            sqlQuery1 += " AND has.`emp_no` =  '" + ReportParams.empNO + "' ";
        }
      
        else
        {

      

        if (!string.IsNullOrEmpty(ReportParams.ZoneID) && ReportParams.ZoneID != "0")
        {

            sqlQuery1 += " AND rz.`Code` = '" + ReportParams.ZoneID + "' ";
        }
        if (!string.IsNullOrEmpty(ReportParams.CityID) && ReportParams.CityID != "0")
        {
            sqlQuery1 += "  AND c.Code='" + ReportParams.CityID + "'";

        }
        else
        {
            sqlQuery1 += "  AND c.Code in (SELECT city_code FROM `lcs_user_location` WHERE Userid = '" + StateHelper.userid + "')";
        }

        if (ReportParams.DivisionID != 0)
        {

            sqlQuery1 += " AND d.`DivisionID` =  " + ReportParams.DivisionID + " ";
        }
        if (ReportParams.BUID != 0)
        {

            sqlQuery1 += " AND bu.`BUID` =  " + ReportParams.BUID + " ";
        }
        if (ReportParams.DeptID != 0)
        {

            sqlQuery1 += " AND hd.`ParentID` =  " + ReportParams.DeptID + " ";
        }
        if (ReportParams.SubDeptID != 0)
        {

            sqlQuery1 += " AND hd.`SDID` =  " + ReportParams.SubDeptID + " ";
        }
        }


        sqlQuery1 += " ORDER BY hd.FullName ASC;";

        using (MySqlConnection con = DAL.GetConnection())
        {
            var rs1 = await con.QueryAsync<dynamic>(sqlQuery1,commandTimeout:int.MaxValue);
            await con.CloseAsync();
            return rs1.ToList();
        }
    }

    public async Task<List<dynamic>> FuelCardDetail()
    {
        int startday = Convert.ToInt32(ConfigurationManager.AppSettings["MonthStartDay"].ToString());
        int endday = Convert.ToInt32(ConfigurationManager.AppSettings["MonthEndDay"].ToString());
        int monthDiff = Convert.ToInt32(ConfigurationManager.AppSettings["MonthStartDiff"].ToString());
        DateTime tmpstartdt = new DateTime();
        DateTime tmpenddt = new DateTime();

        string criteria = "''";
            tmpstartdt = new DateTime(ReportParams.Year, ReportParams.Month, startday).AddMonths(monthDiff);
            tmpenddt = new DateTime(ReportParams.Year, ReportParams.Month, endday);
        using (var con = DAL.GetConnection())
        {

            string sqlQuery = string.Empty;
            if (Convert.ToInt32(ReportParams.ReportType) == 1)
            {
                sqlQuery = $@"SELECT z.`FullName` AS Zone,c.`FullName` AS City, p.`EMP_NO`, p.`NAME`,p.`EMP_STATUS`,
f.`FuelCardName`,f.`FuelCardNo`,ft.`UnitPrice`,SUM(ft.`Quantity`) AS Quantity,SUM(ft.`GrossAmount`) AS GrossAmount,
CONCAT('Fuel Card (',ft.`DriverName`,') ',SUM(ft.`Quantity`),' Ltrs Usage Deduction (','{tmpstartdt.ToString("yyyy-MM-dd")}',' To ','{tmpenddt.ToString("yyyy-MM-dd")}',')' ) AS Remarks
 FROM `hr_employeepersonaldetail` p 
INNER JOIN `hr_fuelcarddetail` f ON f.`Emp_No` = p.`EMP_NO`
INNER  JOIN `hr_fuel_transaction` ft ON ft.`CardNumber` = f.`FuelCardNo`
INNER JOIN `hr_city` c ON c.`Code` = p.`P_CITY_CODE`
INNER JOIN `hr_regionalzones` z ON z.`Code` =c.`RZoneCode`
INNER JOIN `hr_employeedepartmentdetails` dp ON dp.`Emp_No` = p.`EMP_NO` 
INNER JOIN `hr_subdepartment` sdpt ON sdpt.`SDID`= dp.`DeptCode`
INNER JOIN `hr_parentdepartment` pd ON pd.`PDID`=sdpt.`ParentID`
LEFT JOIN   `hr_employeedivisiondetails`emdiv ON emdiv.`Emp_No` = p.`EMP_NO` AND emdiv.`ToDate` IS NULL
LEFT JOIN `lcs_setup`.`divisions` di ON di.`DivisionID` = emdiv.`Divisionid`
LEFT JOIN `lcs_setup`.`businessunit` bu ON bu.`BUID` = pd.`BUID`
WHERE DATE(ft.`DeliveryDate`) BETWEEN '{tmpstartdt.ToString("yyyy-MM-dd")}' AND '{tmpenddt.ToString("yyyy-MM-dd")}' ";

                if (!string.IsNullOrEmpty(ReportParams.empNO))
                {
                    if (!string.IsNullOrEmpty(ReportParams.empNO))
                    {
                        sqlQuery += " and  p.`EMP_NO` = '" + ReportParams.empNO + "'";

                    }
                }
                else
                {
                    if (!string.IsNullOrEmpty(ReportParams.ZoneID) && ReportParams.ZoneID != "00")
                    {

                        sqlQuery += " AND z.`Code`  = '" + ReportParams.ZoneID + "' ";
                    }

                    if (!string.IsNullOrEmpty(ReportParams.CityID) && ReportParams.CityID != "00")
                    {
                        sqlQuery += "  AND c.`Code`= '" + ReportParams.CityID + "'";

                    }
                    else
                    {
                        sqlQuery += "  AND  c.`Code` in (SELECT city_code FROM `lcs_user_location` WHERE Userid = '" + StateHelper.userid + "')";
                    }
                    if (!string.IsNullOrEmpty(ReportParams.DivisionID.ToString()) && ReportParams.DivisionID != 0)
                    {
                        sqlQuery += " and emdiv.`Divisionid` = '" + ReportParams.DivisionID + "'";
                    }

                    if (!string.IsNullOrEmpty(ReportParams.BUID.ToString()) && ReportParams.BUID != 0)
                    {
                        sqlQuery += " and bu.`BUID` = '" + ReportParams.BUID + "'";
                    }

                    if (!string.IsNullOrEmpty(ReportParams.DeptID.ToString()) && ReportParams.DeptID != 0)
                    {
                        sqlQuery += " and pd.`PDID` = '" + ReportParams.DeptID + "'";
                    }

                    if (!string.IsNullOrEmpty(ReportParams.DeptID.ToString()) && ReportParams.DeptID != 0)
                    {
                        sqlQuery += " and dp.`DeptCode` = '" + ReportParams.DeptID + "'";
                    }

                }

                sqlQuery += " GROUP BY  FuelCardNo,EMP_NO,ROUND( ft.`UnitPrice`); ";
            }
            else if (Convert.ToInt32(ReportParams.ReportType) == 2)
            {
                sqlQuery = $@"SELECT z.`FullName` AS Zone,c.`FullName` AS City, p.`EMP_NO`, p.`NAME`
,sdt.`FullName` AS Dept
,ft.`DriverName`
,f.`FuelCardNo`
,DATE_FORMAT(ft.`DeliveryDate`,'%d/%m/%Y') As  DeliveryDate
,ft.`DTime` 
,ft.`ReceiptNumber`
,ft.`SiteName`
,ft.`Quantity`
,ft.`UnitPrice`
,ft.`GrossAmount` AS BillingAmount

  FROM `hr_fuel_transaction` ft 
 LEFT OUTER JOIN `hr_fuelcarddetail` f ON ft.`CardNumber` = f.`FuelCardNo`
INNER JOIN `hr_employeepersonaldetail` p   ON f.`Emp_No` = p.`EMP_NO`
INNER JOIN `hr_city` c ON c.`Code` = p.`P_CITY_CODE`
INNER JOIN `hr_regionalzones` z ON z.`Code` =c.`RZoneCode`
INNER JOIN `hr_employeedivisiondetails` dd ON dd.`Emp_No` = p.`EMP_NO` AND dd.`ToDate` IS NULL
INNER JOIN `hr_employeedepartmentdetails` pdt ON pdt.`Emp_No` = p.`EMP_NO` AND pdt.`ToDate` IS NULL
INNER JOIN `hr_subdepartment` sdt ON sdt.`SDID`=pdt.`DeptCode`
INNER JOIN `hr_parentdepartment` pd ON  pd.`PDID`=sdt.`ParentID`
LEFT JOIN `lcs_setup`.`divisions` di ON di.`DivisionID` = dd.`Divisionid`
LEFT JOIN `lcs_setup`.`businessunit` bu ON bu.`BUID` = pd.Buid
WHERE DATE(ft.`DeliveryDate`) BETWEEN '{tmpstartdt.ToString("yyyy-MM-dd")}' AND '{tmpenddt.ToString("yyyy-MM-dd")}' ";
                if (!string.IsNullOrEmpty(ReportParams.empNO))
                {
                    if (!string.IsNullOrEmpty(ReportParams.empNO))
                    {
                        sqlQuery += " and  p.`EMP_NO` = '" + ReportParams.empNO + "'";

                    }
                }
                else
                {
                    if (!string.IsNullOrEmpty(ReportParams.ZoneID) && ReportParams.ZoneID != "00")
                    {

                        sqlQuery += " AND z.`Code`  = '" + ReportParams.ZoneID + "' ";
                    }

                    if (!string.IsNullOrEmpty(ReportParams.CityID) && ReportParams.CityID != "00")
                    {
                        sqlQuery += "  AND c.`Code`= '" + ReportParams.CityID + "'";

                    }
                    else
                    {
                        sqlQuery += "  AND  c.`Code` in (SELECT city_code FROM `lcs_user_location` WHERE Userid = '" + StateHelper.userid + "')";
                    }

                    //if (!string.IsNullOrEmpty(ReportParams.DivisionID.ToString()) && ReportParams.DivisionID != 0)
                    //{
                    //    sqlQuery += " and di.`Divisionid` = '" + ReportParams.DivisionID + "'";
                    //}

                    //if (!string.IsNullOrEmpty(ReportParams.BUID.ToString()) && ReportParams.BUID != 0)
                    //{
                    //    sqlQuery += " and bu.`BUID` = '" + ReportParams.BUID + "'";
                    //}

                    if (!string.IsNullOrEmpty(ReportParams.DeptID.ToString()) && ReportParams.DeptID != 0)
                    {
                        sqlQuery += " and pd.`PDID` = '" + ReportParams.DeptID + "'";
                    }

                    if (!string.IsNullOrEmpty(ReportParams.DeptID.ToString()) && ReportParams.DeptID != 0)
                    {
                        sqlQuery += " and  sdt.`SDID`= '" + ReportParams.DeptID + "'";
                    }

                }

                sqlQuery += " ORDER BY EMP_NO; ";


            }
            else if (Convert.ToInt32(ReportParams.ReportType) == 3)
            {
                sqlQuery = $@"SELECT 
 ft.`DriverName`
,ft.`CardNumber`
,SUM(ft.`Quantity`) AS Quantity
,SUM(ft.`GrossAmount`) AS BillingAmount

 FROM `hr_fuel_transaction` ft 
 LEFT OUTER JOIN `hr_fuelcarddetail` f ON ft.`CardNumber` = f.`FuelCardNo`
WHERE f.FuelCardNo IS NULL AND DATE(ft.`DeliveryDate`) BETWEEN '{tmpstartdt.ToString("yyyy-MM-dd")}' AND '{tmpenddt.ToString("yyyy-MM-dd")}' GROUP BY ft.`CardNumber`;";
            }

            else
            {
                sqlQuery = $@"SELECT z.`FullName` AS Zone,c.`FullName` AS City, p.`EMP_NO`, p.`NAME`
,f.`FuelCardNo`
,f.FuelCardName
,f.CardLimit
,DATE_FORMAT(f.FromDate,'%Y-%m-%d') AS  FromDate
,DATE_FORMAT(f.ToDate,'%Y-%m-%d') AS  ToDate
,DATE_FORMAT( p.LEFT_DATE,'%Y-%m-%d') AS  LEFT_DATE  
,IFNULL(f.Comments,'') AS Remarks
 FROM `hr_fuelcarddetail` f 
INNER JOIN `hr_employeepersonaldetail` p   ON f.`Emp_No` = p.`EMP_NO`
INNER JOIN `hr_employeedepartmentdetails` pdet ON pdet.`Emp_No` = p.`EMP_NO`
INNER JOIN  `hr_subdepartment` sd ON sd.`SDID`=pdet.`DeptCode`
INNER JOIN  hr_parentdepartment pd ON pd.`PDID`=sd.`ParentID`
INNER JOIN `hr_city` c ON c.`Code` = p.`P_CITY_CODE`
INNER JOIN `hr_regionalzones` z ON z.`Code` =c.`RZoneCode`
WHERE f.FromDate >= CONCAT({ReportParams.Year},'-',{ReportParams.Month},'-','01') ";

                if (!string.IsNullOrEmpty(ReportParams.empNO) && ReportParams.empNO != "")
                {
                    sqlQuery += " and  p.`EMP_NO` = '" + ReportParams.empNO + "'";
                }
                else
                {
                    if(!string.IsNullOrEmpty(ReportParams.ZoneID) && ReportParams.ZoneID!="0")
                    {
                        sqlQuery += " AND z.`Code`  = '" + ReportParams.ZoneID + "' ";
                    }
                    if (!string.IsNullOrEmpty(ReportParams.CityID) && ReportParams.CityID!="0")
                    {
                        sqlQuery += "  AND c.`Code`= '" + ReportParams.CityID + "'";
                    }
                    else
                    {
                        sqlQuery += "  AND  c.`Code` in (SELECT city_code FROM `lcs_user_location` WHERE Userid = '" + StateHelper.userid + "')";
                    }
                    if( ReportParams.DeptID!=0)
                    {
                        sqlQuery += " AND sd.`ParentID`="+ReportParams.DeptID+" ";
                    }
                    if( ReportParams.SubDeptID !=0)
                    {
                        sqlQuery += " AND sd.SDID="+ReportParams.SubDeptID+" ";
                    }

                }

                sqlQuery += " ORDER BY p.`EMP_NO` ";
            }

            DataTable resultSet = DAL.ExecuteDataTable(con, CommandType.Text, sqlQuery);
            
            
            List<dynamic> dynamicDt = resultSet.ToDynamic();
            await con.CloseAsync();
            return dynamicDt;
        }

            


     
    }


    public async Task<List<dynamic>> EmpListReport()
    {


        string criteria = "''";

        using (var con = DAL.GetConnection())
        {
            string sqlQuery = @"SELECT
City.Code CityCode,
City.FullName cityName,
pd.`PDName` Dept,
-- Dept.`SDID` DeptCode,
Dept.FullName sub_deptName,
deptDet.emp_no,
IFNULL(GetEmpCurrentDesignationName(perDet.EMP_NO,NOW()),'NILL')Designation,
-- GetEmpCode(deptDet.emp_no)EmpCode, 
perDet.name `Name`,
perDet.F_NAME,
perDet.NIC_NO,
perDet.`Emp_WalletNumber`,
bnk.`AccountNo` AS BankAccountNo,
IFNULL(GetRoutCode(deptDet.emp_no),'NILL') RouteCode

FROM hr_employeedepartmentdetails deptDet
INNER JOIN `hr_subdepartment` Dept
ON deptDet.DeptCode = Dept.`SDID`
INNER JOIN `hr_parentdepartment` pd ON pd.`PDID`=dept.`ParentID`
INNER JOIN hr_employeepersonaldetail perDet
ON deptDet.emp_no = perDet.emp_no
INNER JOIN hr_city City
ON perDet.`P_CITY_CODE` = City.Code
INNER JOIN `hr_regionalzones` z ON z.`Code`=city.`RZoneCode`
LEFT JOIN `hr_employeebankdetails`  bnk ON bnk.`Emp_No` = perDet.`EMP_NO` AND bnk.`ToDate` IS NULL
LEFT JOIN   `hr_employeedivisiondetails`emdiv ON emdiv.`Emp_No` = perDet.`EMP_NO` AND emdiv.`ToDate` IS NULL
LEFT JOIN `lcs_setup`.`divisions` di ON di.`DivisionID` = emdiv.`Divisionid`
LEFT JOIN `lcs_setup`.`businessunit` bu ON bu.`BUID` = pd.`BUID`
WHERE deptDet.ToDate IS NULL AND perDet.EMP_STATUS = 'A' AND perDet.LEFT_DATE IS NULL  ";


            if (!string.IsNullOrEmpty(ReportParams.ZoneID) && ReportParams.ZoneID != "0")
            {
                sqlQuery += " AND z.`Code`='" + ReportParams.ZoneID + "'";
            }
            if (!string.IsNullOrEmpty(ReportParams.CityID) && ReportParams.CityID != "0")
            {
                sqlQuery += " AND city.`Code`='" + ReportParams.CityID + "'";
            }
            else
            {
                sqlQuery += " AND city.`Code` in (SELECT city_code FROM `lcs_user_location` WHERE Userid = '" + StateHelper.userid + "')";
            }
            if (!string.IsNullOrEmpty(ReportParams.DivisionID.ToString()) && ReportParams.DivisionID != 0)
            {
                sqlQuery += " AND di.`DivisionID`='" + ReportParams.DivisionID + "'";
            }
            if (!string.IsNullOrEmpty(ReportParams.BUID.ToString()) && ReportParams.BUID != 0)
            {
                sqlQuery += " AND bu.`BUID`='" + ReportParams.BUID + "'";
            }
            if (!string.IsNullOrEmpty(ReportParams.DeptID.ToString()) && ReportParams.DeptID != 0)
            {
                sqlQuery += " AND pd.`PDID`='" + ReportParams.DeptID + "'";
            }
            if (!string.IsNullOrEmpty(ReportParams.SubDeptID.ToString()) && ReportParams.SubDeptID != 0)
            {
                sqlQuery += " AND  dept.`SDID`='" + ReportParams.SubDeptID + "'";
            }

            var resultSet = DAL.ExecuteDataTable(con, CommandType.Text, sqlQuery);


            List<dynamic> dynamicDt = resultSet.ToDynamic();
            await con.CloseAsync();
            return dynamicDt;

            #region old code for pdf

            //resultSet.Columns.Remove("RouteCode");
            //ReportsClass rptClass = new ReportsClass(
            //        resultSet,
            //        @"Rpts\empsList.rpt",
            //        "List Of Employees Report",
            //        "Leopards Courier Service Pvt. Ltd",
            //        (Export)0,
            //        Response
            //        );


            //if (Request[rt.CityID] == "00")
            //{
            //    criteria += string.Format("City : {0}", "All Cities".ToDQuote()).ToNewLine();
            //}
            //else
            //{
            //    criteria += string.Format("City : {0}", ddlCity.SelectedItem.Text.Trim().ToDQuote()).ToNewLine();
            //}

            //if (Request[rt.DeptID.ToString()] == "00")
            //{
            //    criteria += string.Format("Department : {0}", "All Departments".ToDQuote()).ToNewLine();

            //}
            //else
            //{
            //    criteria += string.Format("Department : {0}", ddlDepartments.SelectedItem.Text.Trim().ToDQuote()).ToNewLine();
            //}


            //rptClass.Criteria = criteria;
            //rptClass.PrintReport();


            //else
            //{
            //    //Exporting to excel format
            //    //  LCS.ExportToExcel(resultSet, Response, "List_Of_Employees_Report", Context);
            //    ExcelExport exExport = null;
            //    // LCS.ExportToExcel(resultSet,Response,"List_Of_Employees_Report",Context,"deptName","");
            //    float contentSize = 12f;
            //    float headingSize = 14f;
            //    string _mainSheetHeading = "List Of Employees";

            //    if (string.IsNullOrEmpty(ddlCity.SelectedValue))//All Cities
            //    {


            //        exExport = new ExcelExport(
            //                                        true,
            //                                        _mainSheetHeading,
            //                                        100,
            //                                        contentSize,
            //                                        headingSize,
            //                                        true,
            //                                        "cityName",
            //                                        "City :",
            //                                        false
            //                                        );
            //        exExport.MainSheetName = "ListOfEmployees";
            //    }
            //    else //Specific City
            //    {
            //        if (string.IsNullOrEmpty(ddlDepartments.SelectedValue))// All Departs
            //        {
            //            exExport = new ExcelExport(
            //                true,
            //                                            _mainSheetHeading,
            //                                            100,
            //                                            contentSize,
            //                                            headingSize,
            //                                            true,
            //                                            "deptName",
            //                                            "Department:",
            //                                            false
            //                                            );
            //            exExport.MainSheetName = "ListOfEmployees";
            //        }
            //        else
            //        {
            //            exExport = new ExcelExport(
            //                                            true,
            //                                            _mainSheetHeading,
            //                                            100,
            //                                            contentSize,
            //                                            headingSize,
            //                                            false,
            //                                            "",
            //                                            "",
            //                                            false
            //                                            );
            //            exExport.MainSheetName = "ListOfEmployees";
            //        }
            //    }

            //    exExport.ExportToHttpResponse(resultSet, Response, Context, "ListOfEmployees");

            //}
            #endregion

        }



    }

    public async Task<List<dynamic>> EmpListRouteCode()
    {

        using (var con = DAL.GetConnection())
        {

            string query = @"SELECT emp.emp_no, emp.NAME, emp.F_NAME, emp.NIC_NO,di.`Description` AS BUnit, bu.`Name` AS Divison ,pd.`PDName` AS Dept  ,d.FullName AS Sub_dept, j.FullName AS desg, emp.CELL_CONTACT_1, 
IFNULL(GetRoutCode(emp.emp_no),'') AS routecode,City.Code AS CityCode,
City.FullName AS CityName FROM hr_employeepersonaldetail emp
INNER JOIN hr_employeedepartmentdetails ed ON ed.Emp_No = emp.EMP_NO AND ed.ToDate IS NULL
INNER JOIN `hr_subdepartment` d ON d.`SDID` = ed.DeptCode
INNER JOIN `hr_parentdepartment` pd ON pd.`PDID`=d.`ParentID`
INNER JOIN hr_city City ON emp.`P_CITY_CODE`=city.`Code`
INNER JOIN `hr_regionalzones` z ON z.`Code`=city.`RZoneCode`
INNER JOIN hr_employeejobdetails ej ON ej.Emp_No = emp.EMP_NO AND ej.EffectiveTo IS NULL
LEFT JOIN hr_jobs j ON j.Code = ej.JobCode
LEFT JOIN   `hr_employeedivisiondetails`emdiv ON emdiv.`Emp_No` = emp.`EMP_NO` AND emdiv.`ToDate` IS NULL
LEFT JOIN `lcs_setup`.`divisions` di ON di.`DivisionID` = emdiv.`Divisionid`
LEFT JOIN `lcs_setup`.`businessunit` bu ON bu.`BUID` = pd.`BUID`
WHERE emp.LEFT_DATE IS NULL AND emp.EMP_STATUS = 'A'";

            if(!string.IsNullOrEmpty(ReportParams.ZoneID.ToString()) && ReportParams.ZoneID!="0")
            {
                query += " AND z.`Code`='"+ReportParams.ZoneID+"'";
            }
            if(!string.IsNullOrEmpty(ReportParams.CityID.ToString()) && ReportParams.CityID != "0")
            {
                query += " AND  city.`Code`='" + ReportParams.CityID + "'";
            }
            else
            {
                query += " AND  city.`Code` in (SELECT city_code FROM `lcs_user_location` WHERE Userid = '" + StateHelper.userid + "')";
            }
            if(!string.IsNullOrEmpty(ReportParams.DivisionID.ToString()) && ReportParams.DivisionID!=0)
            {
                query += " AND  di.`DivisionID`='" + ReportParams.DivisionID + "'";
            }

            if(!string.IsNullOrEmpty(ReportParams.BUID.ToString()) && ReportParams.BUID!=0)
            {
                query += " AND  bu.`BUID`='"+ReportParams.BUID+"'";
            }
            if(!string.IsNullOrEmpty(ReportParams.DeptID.ToString()) && ReportParams.DeptID!=0)
            {
                query += " AND pd.`PDID`='"+ReportParams.DeptID+"'";
            }
            if(!string.IsNullOrEmpty(ReportParams.SubDeptID.ToString()) && ReportParams.SubDeptID!=0)
            {
                query += " AND d.`SDID`='" + ReportParams.SubDeptID + "'";
            }

            var resultSet = DAL.ExecuteDataTable(con, CommandType.Text, query);

            List<dynamic> dynamicDt = resultSet.ToDynamic();
            await con.CloseAsync();
            return dynamicDt;
        }
    }

    public async Task<List<dynamic>> FuelDetail()
    {
       

            string criteria = "''";

            using (var con = DAL.GetConnection())
            {

                string sqlQuery = string.Empty;


                sqlQuery = $@"SELECT 
rz.`FullName` AS Zone
,c.`FullName` AS City
,f.`Emp_No`,p.`NAME`
,pd.`PDName` AS DeptName
,di.`Description` AS Divison
,bu.`Name` AS Bunit
 ,Dept.`FullName` AS SubDeptName
 ,j.`FullName` AS Designation
 ,p.`NIC_NO`
,ft.`Type`,f.`Fuel_Pday`,f.`Fuel_Mode` 
,fc.`FuelCardName`
,fc.`FuelCardNo`
FROM `hr_employeefueldetails` f
INNER JOIN `hr_employeepersonaldetail` p ON p.`EMP_NO` =f.`Emp_No` 
INNER JOIN `hr_fueltype` ft ON ft.`Code` = f.`Fcode`
INNER JOIN hr_employeedepartmentdetails deptDet  ON deptDet.emp_no = p.`EMP_NO` AND deptDet.TODate IS NULL
INNER JOIN `hr_subdepartment` Dept ON deptDet.DeptCode = Dept.`SDID`
INNER JOIN `hr_parentdepartment` pd ON pd.`PDID`=dept.`ParentID`
INNER JOIN lcs_hr.`hr_employeejobdetails` jd ON p.EMP_NO = jd.Emp_No AND jd.`EffectiveTo` IS NULL
INNER  JOIN lcs_hr.`hr_jobs` j ON jd.`JobCode` = j.Code
INNER JOIN `hr_city` c ON c.`Code` = p.`P_CITY_CODE` 
INNER JOIN lcs_hr.`hr_regionalzones` rz ON rz.`Code` = c.`RZoneCode`
LEFT JOIN `hr_fuelcarddetail` fc ON fc.`Emp_No` = p.`EMP_NO`
LEFT JOIN   `hr_employeedivisiondetails`emdiv ON emdiv.`Emp_No` = p.`EMP_NO` AND emdiv.`ToDate` IS NULL
LEFT JOIN `lcs_setup`.`divisions` di ON di.`DivisionID` = emdiv.`Divisionid`
LEFT JOIN `lcs_setup`.`businessunit` bu ON bu.`BUID` = pd.`BUID`
WHERE f.`ToDate` IS NULL 
AND p.`LEFT_DATE` IS NULL ";

                if (!string.IsNullOrEmpty(ReportParams.ZoneID.ToString()) && ReportParams.ZoneID != "00")
                {

                    sqlQuery += " AND rz.`Code`  = '" + ReportParams.ZoneID + "' ";
                }

                if (!string.IsNullOrEmpty(ReportParams.CityID) && ReportParams.CityID != "00")
                {
                    sqlQuery += "  AND c.`Code`= '" + ReportParams.CityID + "'";    
                }
                  else
                    {
                sqlQuery += "  AND  c.`Code` in (SELECT city_code FROM `lcs_user_location` WHERE Userid = '" + StateHelper.userid + "')";
                  }

                if(!string.IsNullOrEmpty(ReportParams.DivisionID.ToString()) && ReportParams.DivisionID!=0)
                {
                sqlQuery += " AND di.`DivisionID`='" + ReportParams.DivisionID + "'";
                }
                if(!string.IsNullOrEmpty(ReportParams.BUID.ToString()) && ReportParams.BUID!=0)
                {
                sqlQuery += " AND bu.`BUID`='" + ReportParams.BUID + "'";
                }

                if (!string.IsNullOrEmpty(ReportParams.DeptID.ToString()) && ReportParams.DeptID!=0)
            {
                sqlQuery += " AND pd.`PDID`='" + ReportParams.DeptID + "'";
            }


            if (!string.IsNullOrEmpty(ReportParams.SubDeptID.ToString()))
                {
                    if (ReportParams.SubDeptID != 0)
                    {
                        sqlQuery += " and dept.`SDID`= '" + ReportParams.SubDeptID+ "'";

                    }
                }



                sqlQuery += "  ORDER BY Zone,City,DeptName; ";



            DataTable resultSet = DAL.ExecuteDataTable(con, CommandType.Text, sqlQuery);

            List<dynamic> dynamicDt = resultSet.ToDynamic();
            await con.CloseAsync();
            return dynamicDt;
        }


        
      
    }

    public async Task<List<dynamic>> GetAdvanceSalaryVouchers()
    {
        string sqlQuery1 = string.Format($@"SELECT DISTINCT 
  has.Code,
  has.emp_no,
  emp.Name,
d.Name AS `B.Unit`,
  bu.Name AS Division,
  hd.FullName AS Sub_Dept,
  has.Year,
  has.Month,
  has.Amount ,
DATE_FORMAT(has.lPrintDate,'%d/%m/%Y %H:%i:%s' )lPrintDate
,'<span class=""clscheckbox""><input class=""chkADV"" id=""chk"" style=""height:13px !important;opacity:2;""  type=""checkbox"" name= ""chkAD"" ></span>' AS 'Print'
FROM hr_advance_salary has
INNER JOIN hr_employeepersonaldetail emp ON has.emp_no = emp.emp_no
LEFT JOIN hr_employeedepartmentdetails he ON has.emp_no = he.Emp_No AND he.ToDate IS NULL
LEFT JOIN `hr_subdepartment` hd ON he.DeptCode = hd.SDID
INNER JOIN hr_city c ON emp.`P_CITY_CODE` = c.Code
INNER JOIN `hr_regionalzones` rz ON rz.`Code` = c.`RZoneCode`
LEFT JOIN `hr_employeedivisiondetails` dd ON dd.`Emp_No` = emp.`emp_no` AND dd.`ToDate` IS NULL
LEFT JOIN `lcs_setup`.`divisions` d ON d.`DivisionID` = dd.`Divisionid`
LEFT JOIN lcs_hr.`hr_parentdepartment` pd ON pd.`PDID` = hd.`ParentID`
LEFT JOIN `lcs_setup`.`businessunit` bu ON bu.`BUID` = pd.`BUID`
WHERE  has.status='A' AND has.Year =  {ReportParams.Year} AND  has.Month = {ReportParams.Month} ");

        if (!string.IsNullOrEmpty(ReportParams.empNO))
        {

            sqlQuery1 += " AND has.`emp_no` =  '" + ReportParams.empNO + "' ";
        }
        else
        {



            if (!string.IsNullOrEmpty(ReportParams.ZoneID) && ReportParams.ZoneID != "0")
            {

                sqlQuery1 += " AND rz.`Code` = '" + ReportParams.ZoneID + "' ";
            }
            if (!string.IsNullOrEmpty(ReportParams.CityID) && ReportParams.CityID != "0")
            {
                sqlQuery1 += "  AND c.Code='" + ReportParams.CityID + "'";

            }
            else
            {
                sqlQuery1 += "  AND c.Code in (SELECT city_code FROM `lcs_user_location` WHERE Userid = '" + StateHelper.userid + "')";
            }

            if (ReportParams.DivisionID != 0)
            {

                sqlQuery1 += " AND d.`DivisionID` =  " + ReportParams.DivisionID + " ";
            }
            if (ReportParams.BUID != 0)
            {

                sqlQuery1 += " AND bu.`BUID` =  " + ReportParams.BUID + " ";
            }
            if (ReportParams.DeptID != 0)
            {

                sqlQuery1 += " AND hd.`ParentID` =  " + ReportParams.DeptID + " ";
            }
            if (ReportParams.SubDeptID != 0)
            {

                sqlQuery1 += " AND hd.`SDID` =  " + ReportParams.SubDeptID + " ";
            }
        }


        sqlQuery1 += " ORDER BY has.code desc;";

        using (MySqlConnection con = DAL.GetConnection())
        {
            var rs1 = await con.QueryAsync<dynamic>(sqlQuery1, commandTimeout: int.MaxValue);
            await con.CloseAsync();
            return rs1.ToList();
        }
    }

    public async Task<List<dynamic>> Get_Comm_Comparision_Report()
    {

        string _firstMonth = ReportParams.fromDate.Replace('/', '-').ToString();
        _firstMonth = ConvertToOnlyMY(_firstMonth);

        string _secondMonth = ReportParams.ToDate.Replace('/', '-').ToString();
        _secondMonth = ConvertToOnlyMY(_secondMonth);

        string sqlQuery = $@"Call sp_getcommissiondatatwomonths(
                                '{_firstMonth}',
                                '{_secondMonth}',
                                '{ReportParams.ZoneID}',
                                '{ReportParams.CityID}',
                                 {ReportParams.DeptID},
                                 {ReportParams.SubDeptID}, 
                                '{StateHelper.userid}',
                                 {(StateHelper.user_role == "023" ? "1" : "0")})";
        
        using (MySqlConnection con = DAL.GetConnection())
        {

           // var rs1 = await con.QueryAsync<dynamic>(sqlQuery);
            DataTable resultSet = DAL.ExecuteDataTable(con, CommandType.Text, sqlQuery);
            string fMonthName = new DateTime(FindYear(_firstMonth), FindMonthNo(_firstMonth), 1).ToString("MMM", CultureInfo.InvariantCulture);
            string sMonthName = new DateTime(FindYear(_secondMonth), FindMonthNo(_secondMonth), 1).ToString("MMM", CultureInfo.InvariantCulture);

            string fYear = new DateTime(FindYear(_firstMonth), FindMonthNo(_firstMonth), 1).ToString("yyyy", CultureInfo.InvariantCulture);
            string sYear = new DateTime(FindYear(_secondMonth), FindMonthNo(_secondMonth), 1).ToString("yyyy", CultureInfo.InvariantCulture);





            if (resultSet != null && resultSet.Rows.Count > 0)
            {

                resultSet.Columns["PreviousMonth"].ColumnName = fMonthName + "-" + fYear;
                resultSet.Columns["CurrentMonth"].ColumnName = sMonthName + "-" + sYear;

            }
            List<dynamic> dynamicDt = resultSet.ToDynamic();
            await con.CloseAsync();
            return dynamicDt;
        }

    }

    public async Task<List<dynamic>> GetEmployeeInformationReport()
    {
        string sqlQuery1 = string.Empty;
        if (ReportParams.EmpInfoMode == "A")
        {
             sqlQuery1 = string.Format($@"SELECT 
rz.`FullName` AS Zone
,c.`FullName` AS City
,d.`Description` AS BussinessUnit
,bu.`Name` AS Division
,emp.emp_no AS EmpNo
,emp.`NAME`
,DATE_FORMAT(emp.`APPOINT_DATE`, '%d-%m-%Y')  AS APPOINT_DATE
,hd.FullName Department
,j.`FullName` AS Designation
,emp.`NIC_NO`
,'<a  class=""clsVP""><image id=""btnExpand"" src=""../images/rsz_emp.png""/></a>' AS 'View'
  FROM hr_employeepersonaldetail emp
LEFT JOIN hr_employeedepartmentdetails he ON emp.emp_no = he.Emp_No AND he.ToDate IS NULL
LEFT JOIN `hr_subdepartment` hd ON he.DeptCode = hd.SDID
Inner join hr_parentdepartment pd on pd.PDID = hd.ParentID
INNER JOIN hr_city c ON emp.`P_CITY_CODE` = c.Code
INNER JOIN `hr_regionalzones` rz ON rz.`Code` = c.`RZoneCode`
LEFT JOIN `hr_employeedivisiondetails` dd ON dd.`Emp_No` = emp.`emp_no` AND dd.`ToDate` IS NULL
LEFT JOIN `lcs_setup`.`divisions` d ON d.`DivisionID` = dd.`Divisionid`
LEFT JOIN `hr_empbunitdetails` bud ON bud.`Emp_No` = emp.`emp_no` AND bud.`ToDate` IS NULL
LEFT JOIN `lcs_setup`.`businessunit` bu ON bu.`BUID` = bud.`BusinessUnitId`
LEFT JOIN `hr_employeejobdetails` jd ON emp.emp_no = jd.Emp_No AND jd.`EffectiveTo` IS NULL
LEFT JOIN `hr_jobs` j ON j.`Code` = jd.`JobCode` 
Where emp.`LEFT_DATE` IS NULL
");
        }
        else
        {
            sqlQuery1 = string.Format($@"SELECT 
rz.`FullName` AS Zone
,c.`FullName` AS City
,d.`Description` AS BussinessUnit
,bu.`Name` AS Division
,emp.emp_no AS EmpNo
,emp.`NAME`
,DATE_FORMAT(emp.`APPOINT_DATE`, '%d-%m-%Y')  AS APPOINT_DATE
,hd.FullName Department
,j.`FullName` AS Designation
,emp.`NIC_NO`
,'<a  class=""clsVP""><image id=""btnExpand"" src=""../images/rsz_emp.png""/></a>' AS 'View'
  FROM hr_employeepersonaldetail emp
LEFT JOIN hr_employeedepartmentdetails he ON emp.emp_no = he.Emp_No 
LEFT JOIN `hr_subdepartment` hd ON he.DeptCode = hd.SDID
Inner join hr_parentdepartment pd on pd.PDID = hd.ParentID
INNER JOIN hr_city c ON emp.`P_CITY_CODE` = c.Code
INNER JOIN `hr_regionalzones` rz ON rz.`Code` = c.`RZoneCode`
LEFT JOIN `hr_employeedivisiondetails` dd ON dd.`Emp_No` = emp.`emp_no` 
LEFT JOIN `lcs_setup`.`divisions` d ON d.`DivisionID` = dd.`Divisionid`
-- LEFT JOIN `hr_empbunitdetails` bud ON bud.`Emp_No` = emp.`emp_no` AND bud.`ToDate` IS NULL
LEFT JOIN `lcs_setup`.`businessunit` bu ON bu.`BUID` = pd.`BUID`
LEFT JOIN `hr_employeejobdetails` jd ON emp.emp_no = jd.Emp_No 
LEFT JOIN `hr_jobs` j ON j.`Code` = jd.`JobCode` 
Where emp.`LEFT_DATE` IS NOT NULL
");
        }




       
       
       

        if (!string.IsNullOrEmpty(ReportParams.empNO))
        {

            sqlQuery1 += " AND emp.`emp_no` =  '" + ReportParams.empNO + "' ";
        }
        else
        {



            if (!string.IsNullOrEmpty(ReportParams.ZoneID) && ReportParams.ZoneID != "0")
            {

                sqlQuery1 += " AND rz.`Code` = '" + ReportParams.ZoneID + "' ";
            }
            if (!string.IsNullOrEmpty(ReportParams.CityID) && ReportParams.CityID != "0")
            {
                sqlQuery1 += "  AND c.Code='" + ReportParams.CityID + "'";

            }
            else
            {
                sqlQuery1 += "  AND c.Code in (SELECT city_code FROM `lcs_user_location` WHERE Userid = '" + StateHelper.userid + "')";
            }

            if (ReportParams.DivisionID != 0)
            {

                sqlQuery1 += " AND d.`DivisionID` =  " + ReportParams.DivisionID + " ";
            }
            if (ReportParams.BUID != 0)
            {

                sqlQuery1 += " AND pd.`BUID` =  " + ReportParams.BUID + " ";
            }
            if (ReportParams.DeptID != 0)
            {

                sqlQuery1 += " AND pd.`PDID` =  " + ReportParams.DeptID + " ";
            }
            if (ReportParams.SubDeptID != 0)
            {

                sqlQuery1 += " AND hd.`SDID` =  " + ReportParams.SubDeptID + " ";
            }

            if (!string.IsNullOrEmpty(ReportParams.fromDate) && !string.IsNullOrEmpty(ReportParams.ToDate))
            {

                sqlQuery1 += " AND DATE(emp.`APPOINT_DATE`) BETWEEN '"+ConvertToDBFormate(ReportParams.fromDate) + "' AND '" + ConvertToDBFormate(ReportParams.ToDate) + "' ";
            }
        }


        sqlQuery1 += " ORDER BY emp.Name ASC;";

        using (MySqlConnection con = DAL.GetConnection())
        {
            var rs1 = await con.QueryAsync<dynamic>(sqlQuery1);
            await con.CloseAsync();
            return rs1.ToList();
        }
    }
    public async Task<List<dynamic>> GetEmployeeInformationSummaryReport()
    {
        string sqlQuery1 = string.Empty;
        if (ReportParams.EmpInfoMode == "A")
        {
            sqlQuery1 = string.Format($@"SELECT
DISTINCT  empDet.emp_no,
empDet.Name,
empDet.F_NAME,
rz.FullName AS Zone,
UPPER(cities.FullName) empCity,
loc.LocationName,
empDet.attandanceid,
DATE_FORMAT(empDet.`BIRTH_DATE`, '%d-%m-%Y')  AS BIRTH_DATE ,
(SELECT
empTyp.FullName
FROM hr_employeetype empTyp
WHERE empTyp.Code = empDet.EMPLOYEE_TYPE) EMPLOYEE_TYPE,
UPPER(empDet.RELIGION)RELIGION,
UPPER(empDet.NATIONALITY)NATIONALITY,
empDet.EMAIL_ADD,
empDet.NIC_NO,
DATE_FORMAT(empDet.`APPOINT_DATE`, '%d-%m-%Y')  AS APPOINT_DATE,
(CASE empDet.MARITAL_STATUS
WHEN 'S' THEN 'Single' ELSE 'Married'
END) MARITAL_STATUS,
empDet.BLOOD_GRP,
DATE_FORMAT(empDet.`LEFT_DATE`, '%d-%m-%Y')  AS LEFT_DATE ,
(CASE empDet.GENDER
WHEN 'M' THEN 'Male' ELSE 'Female'
END) GENDER,
divis.Name AS BussinessUnit,
bu.Name AS Division,
pd.PDName AS Department,
subdept.FullName AS Sub_Dept,
(SELECT j.FullName FROM hr_employeejobdetails jobDet 
INNER JOIN hr_jobs j ON jobDet.JobCode = j.Code 
WHERE empDet.EMP_NO=jobDet.EMP_NO 
ORDER BY jobDet.Created_Date DESC
LIMIT 1) AS Designation,
empDet.P_ADDRESS_1,
empDet.EOBI_NO,
empDet.CELL_CONTACT_1,
empDet.MARK_OF_ID,
empDet.EMERG_CONTACT_1,
empDet.NTN_NO,
empDet.`generate_salary`,
sd.Name AS ShiftTiming,
CASE WHEN empDet.JobTypeId = 1 THEN 'FULL TIME' WHEN empDet.JobTypeId = 2 THEN 'PART TIME' ELSE '' END AS JobType,
empDet.Comments,
IFNULL(sal.CurrentSalary,GetCurrentSalary(empDet.emp_no, NOW())) AS   BasicSalary,
(SELECT IFNULL(SUM(IFNULL(adDet.Fix_Amount, 0)), 0) AS Allownces FROM `hr_employeead_details` ad
LEFT JOIN hr_allow_ded_details adDet ON ad.AD_Code = adDet.Code  AND ad.EffectiveTo IS NULL  AND ad.`IsFixedAllownce` = 1
WHERE ad.`Emp_No` = empDet.emp_no) AS Allownces
,IFNULL(fd.`Fuel_Mode`,'') AS Fuel_Mode
,IFNULL(fd.`Fuel_Pday`,0) AS Fuel_Pday
FROM hr_employeepersonaldetail empDet 
INNER JOIN hr_city cities ON cities.Code = empDet.P_CITY_CODE 
INNER JOIN `hr_regionalzones` rz ON rz.Code = cities.RZoneCode
INNER JOIN lcs_user_location lul ON empDet.P_CITY_CODE=lul.city_code
INNER JOIN hr_employeedepartmentdetails deptDet ON deptDet.Emp_no = empDet.Emp_no AND deptDet.ToDate IS NULL
INNER JOIN `hr_subdepartment` subdept ON subdept.SDID = deptDet.DeptCode
INNER JOIN `hr_parentdepartment` pd ON pd.PDID = subdept.ParentID
LEFT JOIN lcs_hr.hr_employeelocationdetails ld ON empDet.EMP_NO=ld.Emp_No AND ld.ToDate IS NULL
LEFT JOIN lcs_setup.locations loc ON loc.LocationID=ld.LocationId
LEFT JOIN lcs_hr.`hr_employeedivisiondetails` divDet ON empDet.EMP_NO=divDet.Emp_No AND divDet.ToDate IS NULL
LEFT JOIN lcs_setup.`divisions` divis ON divis.DivisionId=divDet.DivisionId
-- LEFT JOIN `hr_empbunitdetails` bud ON bud.`Emp_No` = empDet.`emp_no` AND bud.`ToDate` IS NULL
LEFT JOIN `lcs_setup`.`businessunit` bu ON bu.`BUID` = pd.BUID
LEFT JOIN lcs_hr.`hr_employeeshifttimings` st ON empDet.EMP_NO=st.Emp_No AND st.ToDate IS NULL
LEFT JOIN lcs_hr.`hr_shiftdetails` sd ON sd.Code=st.ShiftCode
LEFT JOIN `hr_employeefueldetails` fd ON fd.`Emp_No` = empDet.`emp_no` AND fd.`ToDate` IS NULL
LEFT JOIN `hr_fueltype` ft ON ft.`Code` = fd.`Fcode`
LEFT JOIN `hr_salaryprocessed_hdr` sal ON sal.Emp_no = empDet.Emp_no 
AND (`sal`.`SalaryYear` = IF(MONTH((CAST(NOW()AS DATE) - INTERVAL 1 MONTH))=12,
YEAR((CAST(NOW()AS DATE) - INTERVAL 1 YEAR)),YEAR((CAST(NOW()AS DATE) - INTERVAL 1 MONTH)))
AND (`sal`.`SalaryMonth` = MONTH((CAST(NOW()AS DATE) - INTERVAL 2 MONTH))))
WHERE empDet.`LEFT_DATE` IS NULL  " );
        }
        else
        {
            sqlQuery1 = string.Format($@"SELECT
DISTINCT  empDet.emp_no,
empDet.Name,
empDet.F_NAME,
rz.FullName AS Zone,
UPPER(cities.FullName) empCity,
loc.LocationName,
empDet.attandanceid,
DATE_FORMAT(empDet.`BIRTH_DATE`, '%d-%m-%Y')  AS BIRTH_DATE ,
(SELECT
empTyp.FullName
FROM hr_employeetype empTyp
WHERE empTyp.Code = empDet.EMPLOYEE_TYPE) EMPLOYEE_TYPE,
UPPER(empDet.RELIGION)RELIGION,
UPPER(empDet.NATIONALITY)NATIONALITY,
empDet.EMAIL_ADD,
empDet.NIC_NO,
DATE_FORMAT(empDet.`APPOINT_DATE`, '%d-%m-%Y')  AS APPOINT_DATE,
(CASE empDet.MARITAL_STATUS
WHEN 'S' THEN 'Single' ELSE 'Married'
END) MARITAL_STATUS,
empDet.BLOOD_GRP,
DATE_FORMAT(empDet.`LEFT_DATE`, '%d-%m-%Y')  AS LEFT_DATE ,
(CASE empDet.GENDER
WHEN 'M' THEN 'Male' ELSE 'Female'
END) GENDER,
divis.Name AS BussinessUnit,
bu.Name AS Division,
pd.PDName AS Department,
subdept.FullName AS Sub_Dept,
(SELECT j.FullName FROM hr_employeejobdetails jobDet 
INNER JOIN hr_jobs j ON jobDet.JobCode = j.Code 
WHERE empDet.EMP_NO=jobDet.EMP_NO 
ORDER BY jobDet.Created_Date DESC
LIMIT 1) AS Designation,
empDet.P_ADDRESS_1,
empDet.EOBI_NO,
empDet.CELL_CONTACT_1,
empDet.MARK_OF_ID,
empDet.EMERG_CONTACT_1,
empDet.NTN_NO,
empDet.`generate_salary`,
sd.Name AS ShiftTiming,
CASE WHEN empDet.JobTypeId = 1 THEN 'FULL TIME' WHEN empDet.JobTypeId = 2 THEN 'PART TIME' ELSE '' END AS JobType,
empDet.Comments,
IFNULL(sal.CurrentSalary,GetCurrentSalary(empDet.emp_no, NOW())) AS   BasicSalary,
(SELECT IFNULL(SUM(IFNULL(adDet.Fix_Amount, 0)), 0) AS Allownces FROM `hr_employeead_details` ad
LEFT JOIN hr_allow_ded_details adDet ON ad.AD_Code = adDet.Code  AND ad.EffectiveTo IS NULL  AND ad.`IsFixedAllownce` = 1
WHERE ad.`Emp_No` = empDet.emp_no) AS Allownces
,IFNULL(fd.`Fuel_Mode`,'') AS Fuel_Mode
,IFNULL(fd.`Fuel_Pday`,0) AS Fuel_Pday
FROM hr_employeepersonaldetail empDet 
INNER JOIN hr_city cities ON cities.Code = empDet.P_CITY_CODE 
INNER JOIN `hr_regionalzones` rz ON rz.Code = cities.RZoneCode
INNER JOIN lcs_user_location lul ON empDet.P_CITY_CODE=lul.city_code
INNER JOIN hr_employeedepartmentdetails deptDet ON deptDet.Emp_no = empDet.Emp_no AND deptDet.ToDate IS NULL
INNER JOIN `hr_subdepartment` subdept ON subdept.SDID = deptDet.DeptCode
INNER JOIN `hr_parentdepartment` pd ON pd.PDID = subdept.ParentID
LEFT JOIN lcs_hr.hr_employeelocationdetails ld ON empDet.EMP_NO=ld.Emp_No AND ld.ToDate IS NULL
LEFT JOIN lcs_setup.locations loc ON loc.LocationID=ld.LocationId
LEFT JOIN lcs_hr.`hr_employeedivisiondetails` divDet ON empDet.EMP_NO=divDet.Emp_No AND divDet.ToDate IS NULL
LEFT JOIN lcs_setup.`divisions` divis ON divis.DivisionId=divDet.DivisionId
-- LEFT JOIN `hr_empbunitdetails` bud ON bud.`Emp_No` = empDet.`emp_no` AND bud.`ToDate` IS NULL
LEFT JOIN `lcs_setup`.`businessunit` bu ON bu.`BUID` = pd.BUID
LEFT JOIN lcs_hr.`hr_employeeshifttimings` st ON empDet.EMP_NO=st.Emp_No AND st.ToDate IS NULL
LEFT JOIN lcs_hr.`hr_shiftdetails` sd ON sd.Code=st.ShiftCode
LEFT JOIN `hr_employeefueldetails` fd ON fd.`Emp_No` = empDet.`emp_no` AND fd.`ToDate` IS NULL
LEFT JOIN `hr_fueltype` ft ON ft.`Code` = fd.`Fcode`
LEFT JOIN `hr_salaryprocessed_hdr` sal ON sal.Emp_no = empDet.Emp_no 
AND (`sal`.`SalaryYear` = IF(MONTH((CAST(NOW()AS DATE) - INTERVAL 1 MONTH))=12,
YEAR((CAST(NOW()AS DATE) - INTERVAL 1 YEAR)),YEAR((CAST(NOW()AS DATE) - INTERVAL 1 MONTH)))
AND (`sal`.`SalaryMonth` = MONTH((CAST(NOW()AS DATE) - INTERVAL 2 MONTH))))
WHERE empDet.`LEFT_DATE` IS NULL 
");
        }








        if (!string.IsNullOrEmpty(ReportParams.empNO))
        {

            sqlQuery1 += " AND empDet.`emp_no` =  '" + ReportParams.empNO + "' ";
        }
        else
        {



            if (!string.IsNullOrEmpty(ReportParams.ZoneID) && ReportParams.ZoneID != "0")
            {

                sqlQuery1 += " AND rz.`Code` = '" + ReportParams.ZoneID + "' ";
            }
            if (!string.IsNullOrEmpty(ReportParams.CityID) && ReportParams.CityID != "0")
            {
                sqlQuery1 += "  AND cities.Code='" + ReportParams.CityID + "'";

            }
            else
            {
                sqlQuery1 += "  AND cities.Code in (SELECT city_code FROM `lcs_user_location` WHERE Userid = '" + StateHelper.userid + "')";
            }

            if (ReportParams.DivisionID != 0)
            {

                sqlQuery1 += " AND divis.`DivisionID` =  " + ReportParams.DivisionID + " ";
            }
            if (ReportParams.BUID != 0)
            {

                sqlQuery1 += " AND pd.`BUID` =  " + ReportParams.BUID + " ";
            }
            if (ReportParams.DeptID != 0)
            {

                sqlQuery1 += " AND pd.`PDID` =  " + ReportParams.DeptID + " ";
            }
            if (ReportParams.SubDeptID != 0)
            {

                sqlQuery1 += " AND subdept.`SDID` =  " + ReportParams.SubDeptID + " ";
            }

            if (!string.IsNullOrEmpty(ReportParams.fromDate) && !string.IsNullOrEmpty(ReportParams.ToDate))
            {

                sqlQuery1 += " AND DATE(empDet.`APPOINT_DATE`) BETWEEN '" + ConvertToDBFormate(ReportParams.fromDate) + "' AND '" + ConvertToDBFormate(ReportParams.ToDate) + "' ";
            }
        }


        sqlQuery1 += " ORDER BY cities.Code , empDet.emp_no ASC;";

        using (MySqlConnection con = DAL.GetConnection())
        {
            var rs1 = await con.QueryAsync<dynamic>(sqlQuery1);
            await con.CloseAsync();
            return rs1.ToList();
        }
    }

    public async Task<List<dynamic>> EmpPayDetail()
    {
        string sqlQuery1 = string.Empty;
        sqlQuery1 = $@"
SELECT
rz.`FullName` AS Zone,
c.`FullName` AS City,
sdep.`FullName` AS Dept,
d.`Description` AS BussinessUnit,
bu.`Name` AS Division,
  sph.emp_no,
  empDet.Name,
  sph.Dept,
   sdep.FullName departName,  
  sph.BasicSalary,  
  sph.currentsalary,  
  sph.OT_Amount,
  IFNULL(sph.PT_Amount,0)PT_Amount,
  sph.extra_hours_amt,
  sph.extra_days_amt,
  sph.extra_fuel_amt,
  sph.Fuel_Amount,
  sph.CommAmount,
  sph.Allowances,
  sph.GrossPay,
  sph.deductions,
  sph.Loan,
  sph.Advance,
  sph.Tax,
  sph.Total_Deduction,
  sph.NetPay,
  sph.CashPayment,
  sph.Absent_amt
FROM hr_salaryprocessed_hdr sph
INNER JOIN hr_employeepersonaldetail empDet ON sph.emp_no = empDet.emp_no
LEFT JOIN hr_employeedepartmentdetails he ON empDet.emp_no = he.Emp_No AND he.ToDate IS NULL
LEFT JOIN `hr_subdepartment` sdep ON he.DeptCode = sdep.SDID
LEFT JOIN hr_parentdepartment pd ON pd.PDID = sdep.ParentID
INNER JOIN hr_city c ON empDet.`P_CITY_CODE` = c.Code
INNER JOIN `hr_regionalzones` rz ON rz.`Code` = c.`RZoneCode`
LEFT JOIN `hr_employeedivisiondetails` dd ON dd.`Emp_No` = empDet.`emp_no` AND dd.`ToDate` IS NULL
LEFT JOIN `lcs_setup`.`divisions` d ON d.`DivisionID` = dd.`Divisionid`
-- LEFT JOIN `hr_empbunitdetails` bud ON bud.`Emp_No` = empDet.`emp_no` AND bud.`ToDate` IS NULL
LEFT JOIN `lcs_setup`.`businessunit` bu ON bu.`BUID` = pd.`BUID`


where sph.SalaryYear={ReportParams.Year} and sph.SalaryMonth={ReportParams.Month} ";


        if (!string.IsNullOrEmpty(ReportParams.empNO))
        {

            sqlQuery1 += " AND empDet.`emp_no` =  '" + ReportParams.empNO + "' ";
        }
        else
        {



            if (!string.IsNullOrEmpty(ReportParams.ZoneID) && ReportParams.ZoneID != "0")
            {

                sqlQuery1 += " AND rz.`Code` = '" + ReportParams.ZoneID + "' ";
            }
            if (!string.IsNullOrEmpty(ReportParams.CityID) && ReportParams.CityID != "0")
            {
                sqlQuery1 += "  AND c.Code='" + ReportParams.CityID + "'";

            }
            else
            {
                sqlQuery1 += "  AND c.Code in (SELECT city_code FROM `lcs_user_location` WHERE Userid = '" + StateHelper.userid + "')";
            }

            if (ReportParams.DivisionID != 0)
            {

                sqlQuery1 += " AND d.`DivisionID` =  " + ReportParams.DivisionID + " ";
            }
            if (ReportParams.BUID != 0)
            {

                sqlQuery1 += " AND bu.`BUID` =  " + ReportParams.BUID + " ";
            }
            if (ReportParams.DeptID != 0)
            {

                sqlQuery1 += " AND pd.`PDID` =  " + ReportParams.DeptID + " ";
            }
            if (ReportParams.SubDeptID != 0)
            {

                sqlQuery1 += " AND sdep.`SDID` =  " + ReportParams.SubDeptID + " ";
            }


        }


        sqlQuery1 += " ORDER BY sdep.`SDID` ASC;";
        using (MySqlConnection con = DAL.GetConnection())
        {
            var rs1 = await con.QueryAsync<dynamic>(sqlQuery1);
            await con.CloseAsync();
            return rs1.ToList();
        }
    }

    public async Task<List<dynamic>> EmpGraduityDetail()
    {
        string sqlQuery1 = string.Empty;
        if (ReportParams.EmpInfoMode=="A")
        {
            sqlQuery1 = $@"
SELECT 
Zone,City,B_Unit,Division,Dept

,`Emp_no`,`Name`,`NIC_NO`,DATE_FORMAT(APPOINT_DATE,'%Y-%m-%d') AS APPOINT_DATE, City
,GratuityApplicableDate,CONCAT(WYears,' Years, ',WMonths,' Months, ',WDays,' Days') AS WorkingYears
,BasicSalary
-- ,CAST(((BasicSalary*WYears) + ((BasicSalary/12)*WMonths) + ((BasicSalary/12)/30)*WDays) AS DECIMAL(18,2)) AS GratuityAmount
,CAST( (BasicSalary * IF(WMonths < 6, WYears, WYears + 1)) AS DECIMAL(18,2)) AS GratuityAmount
,'<a  class=""clsGR""><image id=""btnExpand"" src=""../images/pdfdownload.png""/></a>' AS 'View'
FROM (
SELECT 
p.`EMP_NO`,p.`NAME`,p.`NIC_NO`
,p.`APPOINT_DATE`,'2015-01-01' AS GratuityApplicableDate
,IF(p.`APPOINT_DATE`<='2015-01-01',TIMESTAMPDIFF(YEAR, '2015-01-01', NOW()),TIMESTAMPDIFF(YEAR, p.`APPOINT_DATE`, NOW())) AS WYears
,IF(p.`APPOINT_DATE`<='2015-01-01',MOD(TIMESTAMPDIFF(MONTH, '2015-01-01', NOW()), 12),MOD(TIMESTAMPDIFF(MONTH, p.`APPOINT_DATE`, NOW()), 12)) AS WMonths
,IF(p.`APPOINT_DATE`<='2015-01-01',FLOOR( TIMESTAMPDIFF( DAY, '2015-01-01', NOW() ) % 30.4 ),FLOOR( TIMESTAMPDIFF( DAY, p.`APPOINT_DATE`, NOW() ) % 30.4 )) AS WDays
,(SELECT `GetCurrentSalary`(p.`EMP_NO`,NOW())) AS `BasicSalary`
, sdep.`FullName` AS Dept
,cty.FullName AS City
,rz.`FullName` AS Zone,
d.`Description` AS B_Unit,
bu.`Name` AS Division
FROM `hr_employeepersonaldetail` p
LEFT JOIN hr_employeedepartmentdetails he ON p.emp_no = he.Emp_No AND he.ToDate IS NULL
LEFT JOIN `hr_subdepartment` sdep ON he.DeptCode = sdep.SDID
LEFT JOIN hr_parentdepartment pd ON pd.PDID = sdep.ParentID
INNER JOIN hr_city cty ON p.`P_CITY_CODE` = cty.Code
INNER JOIN `hr_regionalzones` rz ON rz.`Code` = cty.`RZoneCode`
LEFT JOIN `hr_employeedivisiondetails` dd ON dd.`Emp_No` = p.`emp_no` AND dd.`ToDate` IS NULL
LEFT JOIN `lcs_setup`.`divisions` d ON d.`DivisionID` = dd.`Divisionid`
-- LEFT JOIN `hr_empbunitdetails` bud ON bud.`Emp_No` = p.`emp_no` AND bud.`ToDate` IS NULL
LEFT JOIN `lcs_setup`.`businessunit` bu ON bu.`BUID` = pd.Buid
WHERE  p.`LEFT_DATE` IS NULL AND p.`EMP_STATUS`='A'  ";
        }
        else
        {
            sqlQuery1 = $@"
SELECT 
Zone,City,B_Unit,Division,Dept

,`Emp_no`,`Name`,`NIC_NO`,DATE_FORMAT(APPOINT_DATE,'%Y-%m-%d') AS APPOINT_DATE, City
,GratuityApplicableDate,CONCAT(WYears,' Years, ',WMonths,' Months, ',WDays,' Days') AS WorkingYears
,BasicSalary
-- ,CAST(((BasicSalary*WYears) + ((BasicSalary/12)*WMonths) + ((BasicSalary/12)/30)*WDays) AS DECIMAL(18,2)) AS GratuityAmount
,CAST( (BasicSalary * IF(WMonths < 6, WYears, WYears + 1)) AS DECIMAL(18,2)) AS GratuityAmount
,'<a  class=""clsGR""><image id=""btnExpand"" src=""../images/pdfdownload.png""/></a>' AS 'View'
FROM (
SELECT 
p.`EMP_NO`,p.`NAME`,p.`NIC_NO`
,p.`APPOINT_DATE`,'2015-01-01' AS GratuityApplicableDate
,IF(p.`APPOINT_DATE`<='2015-01-01',TIMESTAMPDIFF(YEAR, '2015-01-01', p.`LEFT_DATE`),TIMESTAMPDIFF(YEAR, p.`APPOINT_DATE`,  p.`LEFT_DATE`)) AS WYears
,IF(p.`APPOINT_DATE`<='2015-01-01',MOD(TIMESTAMPDIFF(MONTH, '2015-01-01',  p.`LEFT_DATE`), 12),MOD(TIMESTAMPDIFF(MONTH, p.`APPOINT_DATE`,  p.`LEFT_DATE`), 12)) AS WMonths
,IF(p.`APPOINT_DATE`<='2015-01-01',FLOOR( TIMESTAMPDIFF( DAY, '2015-01-01',  p.`LEFT_DATE` ) % 30.4 ),FLOOR( TIMESTAMPDIFF( DAY, p.`APPOINT_DATE`,  p.`LEFT_DATE` ) % 30.4 )) AS WDays
,(SELECT `GetCurrentSalary`(p.`EMP_NO`, p.`LEFT_DATE`)) AS `BasicSalary`
, sdep.`FullName` AS Dept
,cty.FullName AS City
,rz.`FullName` AS Zone,
d.`Description` AS B_Unit,
bu.`Name` AS Division
FROM `hr_employeepersonaldetail` p
LEFT JOIN hr_employeedepartmentdetails he ON p.emp_no = he.Emp_No -- AND he.ToDate IS NULL
LEFT JOIN `hr_subdepartment` sdep ON he.DeptCode = sdep.SDID
LEFT JOIN hr_parentdepartment pd ON pd.PDID = sdep.ParentID
INNER JOIN hr_city cty ON p.`P_CITY_CODE` = cty.Code
INNER JOIN `hr_regionalzones` rz ON rz.`Code` = cty.`RZoneCode`
LEFT JOIN `hr_employeedivisiondetails` dd ON dd.`Emp_No` = p.`emp_no` -- AND dd.`ToDate` IS NULL
LEFT JOIN `lcs_setup`.`divisions` d ON d.`DivisionID` = dd.`Divisionid`
-- LEFT JOIN `hr_empbunitdetails` bud ON bud.`Emp_No` = p.`emp_no` -- AND bud.`ToDate` IS NULL
LEFT JOIN `lcs_setup`.`businessunit` bu ON bu.`BUID` = pd.BUID
WHERE  p.`LEFT_DATE` IS NOT NULL AND p.`LEFT_DATE` >= '2019-11-15'  ";
        }


        if (!string.IsNullOrEmpty(ReportParams.empNO))
        {

            sqlQuery1 += " AND p.Emp_no =  '" + ReportParams.empNO + "' ";
        }
        else
        {



            if (!string.IsNullOrEmpty(ReportParams.ZoneID) && ReportParams.ZoneID != "0")
            {

                sqlQuery1 += " AND rz.`Code` = '" + ReportParams.ZoneID + "' ";
            }
            if (!string.IsNullOrEmpty(ReportParams.CityID) && ReportParams.CityID != "0")
            {
                sqlQuery1 += "  AND cty.Code='" + ReportParams.CityID + "'";

            }
            else
            {
                sqlQuery1 += "  AND cty.Code in (SELECT city_code FROM `lcs_user_location` WHERE Userid = '" + StateHelper.userid + "')";
            }

            if (ReportParams.DivisionID != 0)
            {

                sqlQuery1 += " AND d.`DivisionID` =  " + ReportParams.DivisionID + " ";
            }
            if (ReportParams.BUID != 0)
            {

                sqlQuery1 += " AND bu.`BUID` =  " + ReportParams.BUID + " ";
            }
            if (ReportParams.DeptID != 0)
            {

                sqlQuery1 += " AND pd.`PDID` =  " + ReportParams.DeptID + " ";
            }
            if (ReportParams.SubDeptID != 0)
            {

                sqlQuery1 += " AND sdep.`SDID` =  " + ReportParams.SubDeptID + " ";
            }


        }


        sqlQuery1 += "  ) AS xb WHERE xb.WYears > 0 ORDER BY NIC_NO;";
        using (MySqlConnection con = DAL.GetConnection())
        {
            var rs1 = await con.QueryAsync<dynamic>(sqlQuery1,commandTimeout:int.MaxValue);
            await con.CloseAsync();
            return rs1.ToList();
        }
    }


    public async Task<List<dynamic>> HumLeopardAttendanceReport()
    {

        string sqlQuery = string.Empty;
        if (ReportParams.EmpInfoMode == "A")
        {

            if (!string.IsNullOrEmpty(ReportParams.empNO))
            {
                sqlQuery = @"Call attendanceRecord('','',0,0,'" + ReportParams.empNO + "','" + ReportParams.fromDate  + "','" + ReportParams.ToDate + "'," + ReportParams.ViaProcedure + ",'" + StateHelper.userid + "') ";
            }
            else
            {
                sqlQuery = @"Call attendanceRecord('" + ReportParams.ZoneID  + "','" + ReportParams.CityID + "'," +  ReportParams.DeptID + ","+ReportParams.SubDeptID+",'"+ReportParams.empNO+"','" + ReportParams.fromDate + "','" + ReportParams.ToDate + "'," + ReportParams.ViaProcedure + ",'" + StateHelper.userid + "') ";
            }

        }
        else
        {
            sqlQuery = @"SELECT DISTINCT 
 rz.`FullName` AS Zone,c.`FullName` AS City,
 p.`EMP_NO`,p.`NAME`
 ,d.`FullName` AS Dept
 FROM lcs_hr.`hr_employeepersonaldetail` p
 INNER JOIN `lcs_hr`.`hr_city` c ON c.`Code` = p.`P_CITY_CODE` 
 INNER JOIN lcs_hr.`hr_regionalzones` rz ON rz.`Code` =c.`RZoneCode`
 INNER JOIN lcs_hr.hr_employeedepartmentdetails ed ON p.EMP_NO = ed.Emp_No AND ed.ToDate IS NULL
 INNER JOIN lcs_hr.hr_subdepartment d ON ed.DeptCode = d.SDID
 WHERE  p.`LEFT_DATE` IS NULL ";

            if (!string.IsNullOrEmpty(ReportParams.ZoneID) && ReportParams.ZoneID != "0")
            {

                sqlQuery += " AND rz.`Code`  = '" + ReportParams.ZoneID + "' ";
            }

            if (!string.IsNullOrEmpty(ReportParams.CityID) && ReportParams.CityID != "0")
            {
                sqlQuery += "  AND c.`Code`= '" + ReportParams.CityID + "'";

            }
            else
            {
                sqlQuery += "  AND  c.`Code` in (SELECT city_code FROM `lcs_user_location` WHERE Userid = '" + StateHelper.userid + "')";
            }

            if (ReportParams.SubDeptID != 0)
            {
                sqlQuery += " and d.SDID = '" + ReportParams.SubDeptID + "'";

            }
            if (ReportParams.DeptID != 0)
            {
                sqlQuery += " and d.ParentID = '" + ReportParams.DeptID + "'";

            }

            if (!string.IsNullOrEmpty(ReportParams.empNO))
            {
                sqlQuery += " and  p.`EMP_NO` = '" + ReportParams.empNO + "'";

            }

            sqlQuery += " AND NOT EXISTS (SELECT * FROM `hr_mobileappattendence` ma WHERE ma.`EmpNo` = p.`EMP_NO` ); ";
        }
        using (MySqlConnection con = DAL.GetConnection())
        {
            var rs1 = await con.QueryAsync<dynamic>(sqlQuery, commandTimeout: int.MaxValue);
            await con.CloseAsync();
            return rs1.ToList();
        }
    }

    public async Task<List<dynamic>> HumLeopardAttendanceRatioReport()
    {

        string sqlQuery = string.Empty;
        sqlQuery = $@"SELECT rz.`FullName` AS Zone, c.`FullName` AS City ,UCASE(d.`FullName`)  AS Dept,
'{ConvertToDBFormate(ReportParams.fromDate)}' As Date
,COUNT(p.`EMP_NO`) AS Total_Employees
,COUNT(xb.EmpNo) AS Active_Employees
,CONCAT(ROUND(( (COUNT(xb.EmpNo) / COUNT(p.`EMP_NO`)) * 100 ),2),'%') AS Percentage
 FROM `hr_employeepersonaldetail` p
-- inner join `lcs_user`.`tfausercodes` tf on tf.`EmpNo` = p.`EMP_NO`
LEFT OUTER JOIN (SELECT DISTINCT EmpNo  FROM `hr_mobileappattendence`  WHERE `AttendenceDate` = '{ConvertToDBFormate(ReportParams.fromDate)}' ) xb ON xb.EmpNo = p.`EMP_NO` 
INNER JOIN `lcs_hr`.`hr_city` c ON c.`Code` =p.`P_CITY_CODE`
INNER JOIN `hr_regionalzones` rz ON rz.`Code` = c.`RZoneCode`
INNER JOIN `hr_employeedepartmentdetails` dp ON dp.`Emp_No` = p.`EMP_NO` AND dp.`ToDate` IS NULL
INNER JOIN `hr_subdepartment` d ON d.SDID = dp.`DeptCode`
INNER JOIN  `hr_parentdepartment` pd ON pd.`PDID`=d.`ParentID`
LEFT JOIN `hr_employeedivisiondetails` dd ON dd.`Emp_No` = p.`EMP_NO` AND dd.`ToDate` IS NULL
LEFT JOIN `lcs_setup`.`businessunit` bud ON bud.`BUID` =pd.`BUID`
WHERE p.`LEFT_DATE` IS NULL  ";

        if (!string.IsNullOrEmpty(ReportParams.ZoneID) && ReportParams.ZoneID != "0")
        {

            sqlQuery += " AND rz.`Code`  = '" + ReportParams.ZoneID + "' ";
        }

        if (!string.IsNullOrEmpty(ReportParams.CityID) && ReportParams.CityID != "0")
        {
            sqlQuery += "  AND c.`Code`= '" + ReportParams.CityID + "'";

        }
        else
        {
            sqlQuery += "  AND  c.`Code` in (SELECT city_code FROM `lcs_user_location` WHERE Userid = '" + StateHelper.userid + "')";
        }

        if (ReportParams.DivisionID != 0)
        {

            sqlQuery += " AND dd.`DivisionID` =  " + ReportParams.DivisionID + " ";
        }
        if (ReportParams.BUID != 0)
        {

            sqlQuery += " AND bud.`BusinessUnitId` =  " + ReportParams.BUID + " ";
        }

        if (ReportParams.SubDeptID != 0)
        {
            sqlQuery += " and d.SDID = '" + ReportParams.SubDeptID + "'";

        }
        if (ReportParams.DeptID != 0)
        {
            sqlQuery += " and d.ParentID = '" + ReportParams.DeptID + "'";

        }

        sqlQuery += " GROUP BY c.`Code`,d.SDID ORDER BY rz.`FullName`, c.`FullName`,d.`FullName`; ";


        using (MySqlConnection con = DAL.GetConnection())
        {
            var rs1 = await con.QueryAsync<dynamic>(sqlQuery, commandTimeout: int.MaxValue);
            await con.CloseAsync();
            return rs1.ToList();
        }




    }

    public async Task<List<dynamic>> NewJoiningDetails()
    {
        string sqlQuery = string.Empty;
         sqlQuery = $@"SELECT rz.`FullName` AS Zone, c.`FullName` AS City, perDet.EMP_NO, perDet.NAME NAME,DATE_FORMAT(perDet.APPOINT_DATE,'%d/%m/%Y')APPOINT_DATE,
 CASE perDet.dual_job_approve WHEN 'NA'  THEN  'NOT Applicable'  WHEN 'N' THEN 'Not Approved'  ELSE 'Approved' END dual_job,
    (SELECT jbs.FullName FROM hr_employeejobdetails heh INNER JOIN hr_jobs jbs ON heh.JobCode = jbs.Code WHERE heh.Emp_No=perDet.Emp_No ORDER BY heh.Created_Date LIMIT 1) Designation,
   -- (SELECT dept.FullName FROM hr_employeedepartmentdetails deptDet INNER JOIN hr_subdepartment dept ON deptDet.DeptCode = dept.SDID WHERE deptDet.Emp_No=perDet.EMP_NO ORDER BY deptDet.Created_Date DESC LIMIT 1) Department,
 pd.`PDName`  Dept,   
(SELECT `GetEmpDepartmentName`(perDet.EMP_NO,NOW())) Sub_Department,
  
    (SELECT shifts.Name  FROM hr_employeeshifttimings shiftDet INNER JOIN hr_shiftdetails shifts ON shiftDet.ShiftCode = shifts.Code WHERE shiftDet.Emp_No=perDet.EMP_NO ORDER BY shiftDet.ID DESC LIMIT 1) Shift,
     IFNULL((SELECT `FixGrossSalary`(perDet.`EMP_NO`)),0) Salary,
    IFNULL((SELECT CONVERT(CONCAT(fuelDet.Fuel_Mode,'=', fuelDet.Fuel_Pday),CHAR)  FROM hr_employeefueldetails fuelDet WHERE fuelDet.Emp_No=perDet.EMP_NO ORDER BY fuelDet.FromDate DESC LIMIT 1),0) Fuel ,
    IFNULL(GetRoutCode(perDet.EMP_NO),'0')Routes ,    
    IFNULL((SELECT TRUNCATE(exFixed.Amount,0) FROM hr_employee_extras_fixed exFixed WHERE exFixed.Emp_no=perDet.EMP_NO ORDER BY exFixed.FromDate DESC LIMIT 1),0)ExtrasFix,
    IFNULL((SELECT GROUP_CONCAT(CONVERT(CONCAT(extra.Extra_type,'=',extra.Value),CHAR) SEPARATOR ' | ') FROM hr_employeeextras extra WHERE extra.Year={ReportParams.Year} AND extra.Month={ReportParams.Month} AND extra.emp_no=perDet.EMP_NO 
      GROUP BY extra.emp_no      
      ),0)ExtrasMonthly,
    IFNULL((SELECT GROUP_CONCAT(CONVERT(TRUNCATE(advSalary.Amount,0),CHAR) SEPARATOR ' | ') FROM hr_advance_salary advSalary WHERE advSalary.Year={ReportParams.Year} AND advSalary.Month={ReportParams.Month} AND advSalary.emp_no=perDet.EMP_NO GROUP BY advSalary.emp_no ),0)AdvSal,
    IFNULL((SELECT GROUP_CONCAT(CONVERT(CONCAT('@',DATE_FORMAT(disbr.DisbursedDate,'%d/%m/%Y'),'=' ,TRUNCATE(disbr.DisbursedAmount,0)),CHAR) SEPARATOR ' | ')  FROM hr_employeeloandisbursed disbr WHERE YEAR(disbr.DisbursedDate)={ReportParams.Year} AND MONTH(disbr.DisbursedDate)={ReportParams.Month} AND disbr.Emp_No=perDet.EMP_NO GROUP BY disbr.Emp_No ),0)Loans,
  IFNULL((SELECT GROUP_CONCAT(CONVERT(TRUNCATE(pt.Amount,0),CHAR) SEPARATOR '|') FROM hr_employee_parttime pt WHERE pt.Emp_no=perDet.EMP_NO AND pt.ToDate IS NULL GROUP BY pt.Emp_no),0)PartTime,
  IFNULL((SELECT GROUP_CONCAT(CONCAT(ad.ShortName,'=',TRUNCATE(ad.Fix_Amount,0))) FROM hr_employeead_details adDet
    INNER JOIN hr_allow_ded_details ad ON adDet.AD_Code = ad.Code    
    WHERE adDet.Emp_No=perDet.EMP_NO AND adDet.AD_Year={ReportParams.Year} AND 
    adDet.EffectiveTo IS  NULL GROUP BY adDet.Emp_No
    ),0)Allownces,
    IFNULL((SELECT CONCAT(pDet.EMP_NO,'-',pDet.NAME) FROM hr_employeepersonaldetail pDet WHERE pDet.EMP_NO=perDet.emp_replace LIMIT 1),'NILL')ReplaceEmp 
  ,IFNULL((SELECT `FixGrossSalary`(perDet.`emp_replace`)),0) ReplaceEmpSalary  

FROM hr_employeepersonaldetail perDet  
      
INNER JOIN `hr_city` c ON c.`Code` = perDet.`P_CITY_CODE`

INNER JOIN `hr_regionalzones` rz ON rz.`Code` = c.`RZoneCode`
INNER JOIN `hr_employeedepartmentdetails` dp ON dp.`Emp_No` = perDet.`EMP_NO` AND dp.`ToDate` IS NULL
INNER JOIN `hr_subdepartment` d ON d.SDID = dp.`DeptCode`
INNER JOIN `hr_parentdepartment` pd  ON pd.`PDID`=d.`ParentID`
LEFT JOIN `hr_employeedivisiondetails` dd ON dd.`Emp_No` = perDet.`EMP_NO` AND dd.`ToDate` IS NULL
 -- LEFT JOIN `hr_empbunitdetails` bud ON bud.`Emp_No` =perDet.`EMP_NO` AND bud.`ToDate` IS NULL

WHERE perDet.EMP_STATUS <> 'I' AND YEAR(perDet.APPOINT_DATE)={ReportParams.Year} AND MONTH(perDet.APPOINT_DATE)={ReportParams.Month}";

        if (!string.IsNullOrEmpty(ReportParams.ZoneID) && ReportParams.ZoneID != "0")
        {

            sqlQuery += " AND rz.`Code`  = '" + ReportParams.ZoneID + "' ";
        }

        if (!string.IsNullOrEmpty(ReportParams.CityID) && ReportParams.CityID != "0")
        {
            sqlQuery += "  AND c.`Code`= '" + ReportParams.CityID + "'";

        }
        else
        {
            sqlQuery += "  AND  c.`Code` in (SELECT city_code FROM `lcs_user_location` WHERE Userid = '" + StateHelper.userid + "')";
        }

        if (ReportParams.DivisionID != 0)
        {

            sqlQuery += " AND dd.`DivisionID` =  " + ReportParams.DivisionID + " ";
        }
        if (ReportParams.BUID != 0)
        {

            sqlQuery += " AND bud.`BusinessUnitId` =  " + ReportParams.BUID + " ";
        }

        if (ReportParams.SubDeptID != 0)
        {
            sqlQuery += " and d.SDID = '" + ReportParams.SubDeptID + "'";

        }
        if (ReportParams.DeptID != 0)
        {
            sqlQuery += " and d.ParentID = '" + ReportParams.DeptID + "'";

        }



        using (MySqlConnection con = DAL.GetConnection())
        {
            var rs1 = await con.QueryAsync<dynamic>(sqlQuery, commandTimeout: int.MaxValue);
            await con.CloseAsync();
            return rs1.ToList();
        }


    }

    public async Task<List<dynamic>> SalariesDetails()
    {
        string sqlQuery = string.Empty;
        int days = 30; //DateTime.DaysInMonth(ReportParams.Year, ReportParams.Month);

        if (ReportParams.ReportType == 1)
        {
            sqlQuery = $@"SELECT z.FullName AS Zone ,cty.FullName AS City,  hd.`PDName` Depart ,sd.`FullName` Sub_Department
, SUM(s.NetPay) Salary 
FROM hr_salaryprocessed_hdr s 
INNER JOIN hr_employeepersonaldetail he ON s.Emp_No = he.EMP_NO
INNER JOIN hr_subdepartment sd ON sd.`SDID`=s.`Dept`
INNER JOIN `hr_parentdepartment` hd ON hd.`PDID` =sd.`ParentID`
INNER JOIN `hr_city` cty ON cty.Code = he.`P_CITY_CODE`
INNER JOIN lcs_hr.`hr_regionalzones` z ON z.`Code`  = cty.`RZoneCode`
 LEFT JOIN `hr_employeedivisiondetails` dd ON dd.`Emp_No` = he.`EMP_NO` AND dd.`ToDate` IS NULL
-- LEFT JOIN `hr_empbunitdetails` bud ON bud.`Emp_No` = he.`EMP_NO` AND bud.`ToDate` IS NULL
WHERE SalaryYear ={ReportParams.Year} AND SalaryMonth = {ReportParams.Month}";
        }
        else
        {
            sqlQuery = $@"SELECT
 -- GetEmpCode(s.Emp_No) empcode, 
-- he.Emp_WalletNumber,
s.Emp_No  empcode, 
 he.name AS NAME,
z.`FullName` AS Zone,
 cty.FullName AS City,
 (SELECT fullname FROM hr_jobs j INNER JOIN hr_employeejobdetails ej ON ej.jobcode = j.code WHERE ej.emp_no = s.Emp_no AND ej.effectiveto IS NULL LIMIT 1) AS Desig,
--  he.name Name,
  GetRoutCode(s.emp_no) Route,
  pd.PDName AS Dept,
  sd.`FullName` sub_dept,
 -- s.WorkedDays,
  ROUND(`currentsalary`,0) Salary,
  ROUND(s.CashPayment,0) Cash, 
 ROUND(OT_Amount,0) OT,
 ROUND(PT_Amount,0) PT,
ROUND(extra_hours_amt,0) ex_Hrs,
ROUND(extra_days_amt,0) ex_dys,
ROUND(extra_fuel_amt,0) ex_fl,
ROUND(Extra_amount,0) ex_amt,
ROUND(`Extra_Amount_Taxable`,0) AS ex_amt_Taxable,
ROUND(CommAmount,0) Comm,
ROUND(Allowances,0) allow,
ROUND(Fuel_Amount,0) fuel,
ROUND((currentsalary+OT_Amount+PT_Amount+extra_hours_amt+extra_days_amt+extra_fuel_amt+Extra_amount+CommAmount+Allowances+Fuel_Amount+Extra_Amount_Taxable),0) Gross,
ROUND(Tax,0) Tax,
({days}-WorkedDays) Days_Abs,
ROUND(Absent_amt,0) ABS,
ROUND(deductions,0) ded,
ROUND(Loan,0) Loan ,
 ROUND ( Advance,0) Adv,
 ROUND(Fuel_Card_Usage,0) Fuel_Card_Usage, 
ROUND(IFNULL(al.Fix_Amount,0),0) AS Medical_Ded,
 ROUND(Total_Deduction,0) AS Tot_ded,
-- ((currentsalary+s.CashPayment+OT_Amount+PT_Amount+extra_hours_amt+extra_days_amt+extra_fuel_amt+Extra_amount+CommAmount+Allowances+Fuel_Amount) - (Tax+Absent_amt+deductions+Loan+Advance) )NetPay
 ROUND(s.NetPay,0) NetPay,

   CASE WHEN he.generate_salary='N' THEN  0 ELSE ROUND(amount_bank,0)  END AS Bank,
CASE WHEN he.generate_salary='N' THEN  0  WHEN s.Payment_Mode = 'Cheuqe' THEN amount_bank ELSE 0 END AS Cheuqe,
 CASE WHEN he.generate_salary='N' THEN  0 ELSE ROUND(amount_cash,0) END AS Cash1,
 CASE WHEN he.generate_salary='N' THEN  amount_cash+amount_bank ELSE 0 END AS HoldSalary
FROM hr_salaryprocessed_hdr s 
INNER JOIN hr_employeepersonaldetail he ON s.Emp_No = he.EMP_NO
INNER JOIN `hr_subdepartment` sd ON s.Dept = sd.sdid
INNER JOIN hr_parentdepartment pd ON pd.PDID = sd.ParentID
 INNER JOIN `hr_city` cty ON cty.Code = he.P_city_code
INNER JOIN lcs_hr.`hr_regionalzones` z ON z.`Code`  = cty.`RZoneCode` 
 LEFT JOIN `hr_employeedivisiondetails` dd ON dd.`Emp_No` = he.`EMP_NO` AND dd.`ToDate` IS NULL
 LEFT OUTER JOIN hr_employeead_details ad ON ad.Emp_No =  s.EMP_NO AND ad.EffectiveTo IS NULL AND ad.AD_Code = '007234' 
 LEFT JOIN hr_allow_ded_details al ON al.Code = ad.AD_Code 
-- LEFT JOIN `hr_empbunitdetails` bud ON bud.`Emp_No` = he.`EMP_NO` AND bud.`ToDate` IS NULL
WHERE SalaryYear ={ReportParams.Year} AND SalaryMonth = {ReportParams.Month} and he.`IsExecutive`=
";
sqlQuery += StateHelper.user_role == "023" ? "1" : "0";

        }

        //if (!string.IsNullOrEmpty(UserID) && UserID != "")
        //{
        //    if (UserID == "151")
        //    {
        //        sqlQuery += "   AND p.`IsExecutive` = 1";
        //    }
        //    else
        //    {
        //        sqlQuery += "   AND p.`IsExecutive` = 0";
        //    }
        //}
        if (!string.IsNullOrEmpty(ReportParams.ZoneID) && ReportParams.ZoneID != "0")
        {

            sqlQuery += " AND z.`Code`  = '" + ReportParams.ZoneID + "' ";
        }

        if (!string.IsNullOrEmpty(ReportParams.CityID) && ReportParams.CityID != "0")
        {
            sqlQuery += "  AND cty.`Code`= '" + ReportParams.CityID + "'";

        }
        else
        {
            sqlQuery += "  AND  cty.`Code` in (SELECT city_code FROM `lcs_user_location` WHERE Userid = '" + StateHelper.userid + "')";
        }

        if (ReportParams.DivisionID != 0)
        {

            sqlQuery += " AND dd.`DivisionID` =  " + ReportParams.DivisionID + " ";
        }
        if (ReportParams.BUID != 0)
        {

            sqlQuery += " AND hd.BUID =  " + ReportParams.BUID + " ";
        }

        if (ReportParams.SubDeptID != 0)
        {
            sqlQuery += " and sd.`SDID` = '" + ReportParams.SubDeptID + "'";

        }
        if (ReportParams.DeptID != 0)
        {
            sqlQuery += " and sd.`ParentID` = '" + ReportParams.DeptID + "'";

        }

        if (ReportParams.PaymentMode!=0)
        {
            if (ReportParams.PaymentMode == 1)
            {
                sqlQuery += " AND s.amount_bank > 0";
            }
            else
            {
                sqlQuery += " AND s.amount_cash > 0";
            }
        }

        if (ReportParams.ReportType == 1)
        {
            sqlQuery += " GROUP BY sd.`SDID` ";

        }
        else
        {
            sqlQuery += " order by route asc";
        }

            using (MySqlConnection con = DAL.GetConnection())
        {
            var rs1 = await con.QueryAsync<dynamic>(sqlQuery, commandTimeout: int.MaxValue);
            await con.CloseAsync();
            return rs1.ToList();
        }


    }

    public async Task<List<dynamic>> Salaries_Summary_Accounts()
    {
        string sqlQuery = string.Empty;
        int days = DateTime.DaysInMonth(ReportParams.Year, ReportParams.Month);
        if (ReportParams.ReportType == 1)
        {
            sqlQuery = $@"Select z.FullName AS Zone ,cty.FullName AS City,";
            
        }
        else
        {
            sqlQuery = $@"SELECT
z.FullName AS Zone ,cty.FullName AS City,
he.emp_no AS empcode,
 -- GetEmpCode(s.Emp_No) empcode, 
 --    GetRouteCodeWithName(S.emp_no) NAME,
 he.Name,
  GetRoutCode(s.emp_no) route,";
        }

        sqlQuery += $@"
 hd.PDName dept,
  sd.`FullName` AS Sub_dept,
 -- s.WorkedDays,
  (BasicSalary+s.CashPayment)-s.Absent_amt salary, 
 OT_Amount OT,
  PT_Amount PT,
extra_hours_amt ex_Hrs,
extra_days_amt ex_dys,
extra_fuel_amt ex_fl,
Extra_amount ex_amt,
CommAmount Comm,
Allowances allow,
Fuel_Amount fuel,
(BasicSalary+s.CashPayment+OT_Amount+PT_Amount+extra_hours_amt+extra_days_amt+extra_fuel_amt+Extra_amount+CommAmount+Allowances+Fuel_Amount)-s.Absent_amt Gross,
Tax,
Loan Loan,
Advance Adv,
IFNULL((SELECT  IFNULL(SUM(hsd.Amount),0) FROM hr_salaryprocessed_dtl hsd WHERE hsd.SalaryYear=2022 AND hsd.SalaryMonth=3 AND hsd.type='D' AND hsd.EMP_NO=s.Emp_No AND hsd.Deduction_Type='MH' GROUP BY hsd.emp_no),0) MH,
IFNULL((SELECT IFNULL(SUM(hsd.Amount),0)  FROM hr_salaryprocessed_dtl hsd WHERE hsd.SalaryYear=2022 AND hsd.SalaryMonth=3 AND hsd.type='D' AND hsd.EMP_NO=s.Emp_No AND hsd.Deduction_Type='LT' GROUP BY hsd.emp_no),0) Late,
IFNULL((SELECT IFNULL(SUM(hsd.Amount),0)  FROM hr_salaryprocessed_dtl hsd WHERE hsd.SalaryYear=2022 AND hsd.SalaryMonth=3 AND hsd.type='D' AND hsd.EMP_NO=s.Emp_No AND hsd.Deduction_Type='SP' GROUP BY hsd.emp_no),0) SP,
IFNULL((SELECT IFNULL(SUM(hsd.Amount),0)  FROM hr_salaryprocessed_dtl hsd WHERE hsd.SalaryYear=2022 AND hsd.SalaryMonth=3 AND hsd.type='D' AND hsd.EMP_NO=s.Emp_No AND hsd.Deduction_Type='PF' GROUP BY hsd.emp_no),0) others,
(s.Loan+s.Advance+s.Tax+s.deductions) tot_ded,
 -- ((BasicSalary+s.CashPayment+OT_Amount+PT_Amount+extra_hours_amt+extra_days_amt+extra_fuel_amt+Extra_amount+CommAmount+Allowances+Fuel_Amount) - (Tax+Absent_amt+deductions+Loan+Advance) )NetPay
  s.NetPay
FROM hr_salaryprocessed_hdr s 
INNER JOIN hr_employeepersonaldetail he ON s.Emp_No = he.EMP_NO
INNER JOIN hr_subdepartment sd ON sd.SDID =s.Dept
INNER JOIN `hr_parentdepartment` hd ON sd.`ParentID` = hd.PDID
INNER JOIN `hr_city` cty ON cty.Code = he.`P_CITY_CODE`
INNER JOIN lcs_hr.`hr_regionalzones` z ON z.`Code`  = cty.`RZoneCode`
LEFT JOIN `hr_employeedivisiondetails` dd ON dd.`Emp_No` = he.`EMP_NO` AND dd.`ToDate` IS NULL
LEFT JOIN `lcs_setup`.`businessunit` bu ON bu.`BUID` = hd.BUID
-- LEFT JOIN `hr_empbunitdetails` bud ON bud.`Emp_No` = he.`EMP_NO` AND bud.`ToDate` IS NULL
WHERE SalaryYear ={ReportParams.Year} AND SalaryMonth = {ReportParams.Month}";



        if (!string.IsNullOrEmpty(ReportParams.ZoneID) && ReportParams.ZoneID != "0")
        {

            sqlQuery += " AND z.`Code`  = '" + ReportParams.ZoneID + "' ";
        }

        if (!string.IsNullOrEmpty(ReportParams.CityID) && ReportParams.CityID != "0")
        {
            sqlQuery += "  AND cty.`Code`= '" + ReportParams.CityID + "'";

        }
        else
        {
            sqlQuery += "  AND  cty.`Code` in (SELECT city_code FROM `lcs_user_location` WHERE Userid = '" + StateHelper.userid + "')";
        }

        if (ReportParams.DivisionID != 0)
        {

            sqlQuery += " AND dd.`DivisionID` =  " + ReportParams.DivisionID + " ";
        }
        if (ReportParams.BUID != 0)
        {

            sqlQuery += " AND bu.`BUID` =  " + ReportParams.BUID + " ";
        }

        if (ReportParams.SubDeptID != 0)
        {
            sqlQuery += " AND sd.sdid = '" + ReportParams.SubDeptID + "'";

        }
        if (ReportParams.DeptID != 0)
        {
            sqlQuery += " and hd.PDID = '" + ReportParams.DeptID + "'";

        }


        if (ReportParams.ReportType == 1)
        {
            sqlQuery += " GROUP BY hd.PDID ";

        }
        else
        {
            sqlQuery += " order by route asc";
        }

        using (MySqlConnection con = DAL.GetConnection())
        {
            var rs1 = await con.QueryAsync<dynamic>(sqlQuery, commandTimeout: int.MaxValue);
            await con.CloseAsync();
            return rs1.ToList();
        }

    }

    public async Task<List<dynamic>> basicSalaryComparisonReport()
    {
      


            using (var con = DAL.GetConnection())
            {

                            string sqlQuery = @"
         
SELECT *, (DeptStrenth1 - DeptStrenth2) AS HeadCountDiff,(BasicSalry1-BasicSalry2) AS DiffOfBasicSalary  FROM (
SELECT  d.`FullName` AS Dept 
,(SELECT COUNT(Emp_no) FROM getsalaryDataLastTwoMonths WHERE SalaryMonth = MONTH(DATE_SUB(DATE(NOW()),INTERVAL 2 MONTH)) AND SalaryYear = YEAR(DATE_SUB(DATE(NOW()),INTERVAL 2 MONTH)) AND Dept = d.`SDID`) AS DeptStrenth2
,IFNULL((SELECT IncrementAmt FROM  getIncrementDataLastTwoMonths WHERE incMonth = MONTH(DATE_SUB(DATE(NOW()),INTERVAL 2 MONTH)) AND incYear = YEAR(DATE_SUB(DATE(NOW()),INTERVAL 2 MONTH)) AND DeptCode = d.`SDID`),0) AS Increment2
,IFNULL((SELECT SUM(`currentsalary`) FROM getsalaryDataLastTwoMonths WHERE SalaryMonth = MONTH(DATE_SUB(DATE(NOW()),INTERVAL 2 MONTH)) AND SalaryYear = YEAR(DATE_SUB(DATE(NOW()),INTERVAL 2 MONTH)) AND Dept = d.`SDID`),0) AS BasicSalry2
,(SELECT COUNT(Emp_no) FROM getsalaryDataLastTwoMonths WHERE SalaryMonth = MONTH(DATE_SUB(DATE(NOW()),INTERVAL 1 MONTH)) AND SalaryYear = YEAR(DATE_SUB(DATE(NOW()),INTERVAL 1 MONTH)) AND Dept = d.`SDID`) AS DeptStrenth1
,IFNULL((SELECT IncrementAmt FROM  getIncrementDataLastTwoMonths WHERE incMonth = MONTH(DATE_SUB(DATE(NOW()),INTERVAL 1 MONTH)) AND incYear = YEAR(DATE_SUB(DATE(NOW()),INTERVAL 1 MONTH)) AND DeptCode = d.`SDID`),0) AS Increment1
,IFNULL((SELECT SUM(`currentsalary`) FROM getsalaryDataLastTwoMonths WHERE SalaryMonth = MONTH(DATE_SUB(DATE(NOW()),INTERVAL 1 MONTH)) AND SalaryYear = YEAR(DATE_SUB(DATE(NOW()),INTERVAL 1 MONTH)) AND Dept = d.`SDID`),0) AS BasicSalry1
FROM `hr_subdepartment` d
INNER JOIN `hr_parentdepartment` pd ON pd.`PDID`=d.`ParentID` ";




                if (ReportParams.DeptID!=0)
                {
                    sqlQuery += " WHERE pd.`PDID`  = '" + ReportParams.DeptID + "' ";
                }

                if (ReportParams.SubDeptID!=0)
                {
                    sqlQuery += " AND d.`SDID`='" + ReportParams.SubDeptID + "'";
                }


                sqlQuery += " GROUP BY d.`SDID`) AS xb  ;";

                DataTable resultSet = DAL.ExecuteDataTable(con, CommandType.Text, sqlQuery);
                if (resultSet != null && resultSet.Rows.Count > 0)
                {

                    string previousMonth = DateTime.Now.AddMonths(-1).ToString("MMM");
                    string twoMonthAgo = DateTime.Now.AddMonths(-2).ToString("MMM");

                    resultSet.Columns["DeptStrenth1"].ColumnName = "DeptStrength" + previousMonth;
                    resultSet.Columns["Increment1"].ColumnName = "Increment" + previousMonth;
                    resultSet.Columns["BasicSalry1"].ColumnName = "BasicSalary" + previousMonth;

                    resultSet.Columns["DeptStrenth2"].ColumnName = "DeptStrength" + twoMonthAgo;
                    resultSet.Columns["Increment2"].ColumnName = "Increment" + twoMonthAgo;
                    resultSet.Columns["BasicSalry2"].ColumnName = "BasicSalary" + twoMonthAgo;

                  
                }
            List<dynamic> dynamicDt = resultSet.ToDynamic();
            await con.CloseAsync();
            return dynamicDt; 
        }


        
       



        
    }



    public async Task<List<dynamic>> Deduction_Detail()
    {
        using (var con = DAL.GetConnection())
        {
            string sqlQuery = "";

            sqlQuery = @"SELECT
      hsd.SalaryYear,
      hsd.SalaryMonth,
      hsd.emp_no,
      GetRouteCodeWithName(hsd.emp_no) NAME,
         pd.`PDName` AS Department,
      hd.FullName Sub_Department,
      UPPER(SUBSTR(hsd.DESCRIPTION, 15, LENGTH(hsd.DESCRIPTION))) DESCRIPTION,
      hsd.Amount,
      hsd.Deduction_Type,
      hsd.Type
    FROM hr_salaryprocessed_dtl hsd
      INNER JOIN hr_salaryprocessed_hdr hsh
        ON hsd.SalaryYear = hsh.SalaryYear AND hsd.SalaryMonth = hsh.SalaryMonth AND hsd.emp_no = hsh.emp_no
 INNER JOIN  hr_employeepersonaldetail pdet ON pdet.`EMP_NO` = hsd.`emp_no` AND pdet.`LEFT_DATE` IS NULL
      INNER JOIN `hr_subdepartment` hd
        ON hsh.Dept = hd.`SDID`
    INNER JOIN hr_parentdepartment pd ON pd.`PDID`=hd.`ParentID`
    WHERE hsd.SalaryYear = @year AND hsd.SalaryMonth = @month AND hsd.Type = 'D' ";

            if(ReportParams.CityID !="0")
            {
                sqlQuery += " AND pdet.`P_CITY_CODE`='"+ReportParams.CityID+"' ";
            }

            if (ReportParams.DeptID != 0)
            {
                sqlQuery += " AND  pd.`PDID`="+ReportParams.DeptID+" ";
            }

            if(ReportParams.SubDeptID!=0)
            {
                sqlQuery += " AND hd.`SDID`=@dept ";
            }

            if(ReportParams.ExtraTypeId!=0 && !string.IsNullOrEmpty(ReportParams.ExtraTypeId.ToString()))
            {
                sqlQuery += " AND hsd.Deduction_Type = "+ReportParams.ExtraTypeId+"";
            }
   
           sqlQuery +=" ORDER BY hd.FullName ASC";


        List<MySqlParameter> _params = new List<MySqlParameter>();
       
            _params.Add(new MySqlParameter("@year", ReportParams.Year));
            _params.Add(new MySqlParameter("@month", ReportParams.Month));  
            _params.Add(new MySqlParameter("@dept", ReportParams.SubDeptID));

            DataTable resultSet = DAL.ExecuteDataTable(con, CommandType.Text, sqlQuery, _params.ToArray()); 
            List<dynamic> dynamicDt = resultSet.ToDynamic();
            await con.CloseAsync();
            return dynamicDt;
        }

    }

  
    
    public async Task<List<dynamic>> COD_Detail()
    {
        
            using (var con = DAL.GetConnection())
            {
                string query = @"SELECT cod.`Cour_id`,c.`FullName` AS City ,cod.`CnCount`,Cod.`Commission`,cod.`CODBonus`,cod.`CODDeduction` FROM hr_codcommission cod 
                                 INNER JOIN hr_city c ON c.`Code`=cod.`City`
                                 WHERE cod.`year`=" + ReportParams.Year + " AND cod.`month`=" + ReportParams.Month + " ";
                if (!string.IsNullOrEmpty(ReportParams.ZoneID) && ReportParams.ZoneID != "0")
                {
                    if (!string.IsNullOrEmpty(ReportParams.CityID) && ReportParams.CityID != "0")
                    {
                        query += "AND cod.`City` = '" + ReportParams.CityID + "' ";
                    }
                    else
                    {
                        query += "AND (cod.`City` IN ( SELECT cc.`Code` FROM hr_city  cc WHERE cc.`RZoneCode`='" + ReportParams.ZoneID + "' )) ";
                    }
                }
                else
                {
                    query += " AND (cod.`City` IN ( " + StateHelper.usercities + " )) ";
                }

                query += " ORDER BY City,Cour_id;";

                 DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, query);
                 List<dynamic> dynamicDt = dt.ToDynamic();
                 await con.CloseAsync();
                 return dynamicDt;



        }
        
       
    }

    public async Task<List<dynamic>> Consignment_Detail()
    {
       
        var tmpstartdt = new DateTime(ReportParams.Year, ReportParams.Month, startday).AddMonths(monthDiff);
        var tmpenddt = new DateTime(ReportParams.Year, ReportParams.Month, endday);

        using (var con = DAL.GetConnection())
        {
            string query = @"
                             SELECT  hcc.`CN_Number`
                            ,hcc.`Arivl_Dest`
                           ,IFNULL((SELECT CityName FROM lcs_setup.citytest c WHERE c.CityID =hcc.Arivl_Dest),(SELECT LocationName FROM lcs_setup.locations l WHERE l.HubID = hcc.Arivl_Dest )  ) AS Arivl_Dest_City
                            ,hcc.`Cour_id`
                            ,DATE_FORMAT(hcc.`Cour_date`,'%Y-%m-%d') AS Cour_date
                            ,DATE_FORMAT( hcc.`Delivery_date` ,'%Y-%m-%d') AS Delivery_date
                            ,hcc.`Delivery_time`
,hcc.CN_STATUS
,hcc.DateDif
                            ,hcc.`Weight`,hcc.`Cr_Amount`
                            ,hcc.`Cr_Depositslip`
                            ,DATE_FORMAT( hcc.`Cr_Entry_Date` ,'%Y-%m-%d') AS  Cr_Entry_Date
                            FROM `hr_cod_consignments` hcc 
                          
WHERE hcc.Cour_date BETWEEN '" + tmpstartdt.ToString("yyyy-MM-dd") + "' AND '" + tmpenddt.ToString("yyyy-MM-dd") + "' ";
            if (!string.IsNullOrEmpty(ReportParams.RouteCode.Trim()))
            {
                query += "  AND hcc.Cour_id = '" +ReportParams.RouteCode + "' ";
            }
            else
            {

                if (!string.IsNullOrEmpty(ReportParams.CityID) && ReportParams.CityID != "0")
                {
                    query += $@"   AND hcc.Arivl_Dest in (SELECT DISTINCT `BStationId` FROM lcs_hr.`hr_locationmapping` lm 
WHERE lm.GlLocationId IN(SELECT l.LocationID FROM lcs_setup.locations l
WHERE l.BILLINGCITYID = (SELECT c.station_id FROM lcs_hr.hr_city c WHERE c.Code =  '{ReportParams.CityID}')) AND BStationId IS NOT NULL) ;";
                }
                else
                {
                    // query += "  AND hcc.Arivl_Dest IN( SELECT Station_id FROM hr_city WHERE RZoneCode = '" + ddlZone.SelectedValue.ToString() + "') ";
                }


            }

            DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, query);
            List<dynamic> dynamicDt = dt.ToDynamic();
            await con.CloseAsync();
            return dynamicDt;

        }


    }


public async Task<List<dynamic>> SalaryComparisonReport()
    {

        string _firstMonth = ReportParams.fromDate.Replace('/', '-').ToString();
        _firstMonth = ConvertToOnlyMY(_firstMonth);

        string _secondMonth = ReportParams.ToDate.Replace('/', '-').ToString();
        _secondMonth = ConvertToOnlyMY(_secondMonth);

        string sqlQuery = $@"Call sp_getsalarydatatwomonths(
                                '{_firstMonth}',
                                '{_secondMonth}',
                                '{ReportParams.ZoneID}',
                                '{ReportParams.CityID}',
                                {ReportParams.DeptID},
                                {ReportParams.SubDeptID},
                                '{StateHelper.userid}',
                                {(StateHelper.user_role == "023" ? "1" : "0")},
                                {ReportParams.DivisionID},
                                {ReportParams.BUID})";



        using (MySqlConnection con = DAL.GetConnection())
        {

            // var rs1 = await con.QueryAsync<dynamic>(sqlQuery);
            DataTable resultSet = DAL.ExecuteDataTable(con, CommandType.Text, sqlQuery);
            string fMonthName = new DateTime(FindYear(_firstMonth), FindMonthNo(_firstMonth), 1).ToString("MMM", CultureInfo.InvariantCulture);
            string sMonthName = new DateTime(FindYear(_secondMonth), FindMonthNo(_secondMonth), 1).ToString("MMM", CultureInfo.InvariantCulture);

            string fYear = new DateTime(FindYear(_firstMonth), FindMonthNo(_firstMonth), 1).ToString("yyyy", CultureInfo.InvariantCulture);
            string sYear = new DateTime(FindYear(_secondMonth), FindMonthNo(_secondMonth), 1).ToString("yyyy", CultureInfo.InvariantCulture);





            if (resultSet != null && resultSet.Rows.Count > 0)
            {

                resultSet.Columns["PreviousMonthBasicPay"].ColumnName = "BasicPay(" + fMonthName + "-" + fYear + ")";
                resultSet.Columns["PreviousMonthAllowances"].ColumnName = "Allowances(" + fMonthName + "-" + fYear + ")";
                resultSet.Columns["PreviousTotal"].ColumnName = "Total(" + fMonthName + "-" + fYear + ")";

                resultSet.Columns["CurrentMontBasicPay"].ColumnName = "BasicPay(" + sMonthName + "-" + sYear + ")";
                resultSet.Columns["CurrentMontAllowances"].ColumnName = "Allowances(" + sMonthName + "-" + sYear + ")";
                resultSet.Columns["CurrentTotal"].ColumnName = sMonthName + "Total(" + sMonthName + "-" + sYear + ")";

            }
            List<dynamic> dynamicDt = resultSet.ToDynamic();
            await con.CloseAsync();
            return dynamicDt;
        }

    }


}

public static class DataTableExtensions
{
    public static List<dynamic> ToDynamic(this DataTable dt)
    {
        var dynamicDt = new List<dynamic>();
        foreach (DataRow row in dt.Rows)
        {
            dynamic dyn = new System.Dynamic.ExpandoObject();
            dynamicDt.Add(dyn);
            foreach (DataColumn column in dt.Columns)
            {
                var dic = (IDictionary<string, object>)dyn;
                dic[column.ColumnName] = row[column];
            }
        }
        return dynamicDt;
    }
}