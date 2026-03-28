using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.IO;
using System.Text;
using System.Web.Services;
using AjaxControlToolkit;
using System.Xml.Serialization;
using System.Globalization;


public partial class pay_slips : Page
{

	string page_id = "";
	protected void Page_PreInit(object sender, EventArgs e)
	{
		Label title = (Label)Master.FindControl("_pageTitle");
		title.Text = "Pay Slips";
		DataRow dr = LCS.checkrights("004", "002", "001"); page_id = "004002001";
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
		//  btnupdate.Enabled = false;
		//  btndelete.Enabled = false;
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
		if (Session["userid"] != null && LCS.checkappsession(Session["userid"].ToString()))
		{
			pnlmessage.Visible = false;
			try
			{
				if (!IsPostBack)
				{
					BindZones();
					BindCities();
					GetData();
					buttonscheck();
					bindCombo(ddlDepartments);
					dept_CheckedChanged(null, null);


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
		BindParentDept();
	}



	private void TemperoryEmployeePaySlip()
	{
		try
		{
			int result = 0;
			string criteria = "''";
			StringBuilder sqlQuery = new StringBuilder();

			sqlQuery.Append($@"
SELECT   
 s.SalaryYear AS YEAR,
s.SalaryMonth AS MONTH,
s.Emp_No,
GetEmpCode(s.emp_no) emp_code,
p.APPOINT_DATE,
CONCAT(CONCAT(CONVERT(s.SalaryYear,CHAR),CONVERT(s.Salarymonth,CHAR),RIGHT(s.Emp_No,5)),' | ',IFNULL(p.Emp_WalletNumber,'N/A')) voucherno,
GetRouteCodeWithName(s.emp_no) NAME,
GetRoutCode(s.emp_no) route,
Dept,
CONCAT( pd.`PDName` ,'-',d.FullName,' (',hc.FullName,')-',l.`LocationName`) fullname,
SalaryProcessedDate,
Round(p.BasicSalary,0) as BasicSalary,
s.SalaryAdExtraFixed as CashPayment,
WorkedDays,
currentsalary,
AbsentDays,
RAbsentDays,
Absent_amt,
OT_Amount,
PT_Amount,
extra_hours,
extra_hours_amt,
extra_days,
extra_days_amt,
extra_fuel,
extra_fuel_amt,
 extra_amount,
 
-- extra_amount,
Fuel_pday,
Fuel_days,
(SELECT Fuel_Mode FROM `hr_employeefueldetails` WHERE Emp_no = @Emp_No AND ToDate IS NULL) AS Fuel_Mode,
Fuel_Amount,
Fuel_Card_Usage,
FuelCard_Qty_Usage,
CommAmount,
Allowances,
deductions,
Loan,
loan_balance,
Advance,
Tax,
GrossPay,
Total_Deduction,
NetPay,
CashPayment,
amount_bank,
amount_cash,
payment_mode,
s.Comments,IFNULL(hss.status,'ORIGINAL') STATUS,
p.CELL_CONTACT_1 AS ContactNo
FROM hr_salaryprocessed_hdr s 
INNER JOIN hr_employeepersonaldetail p ON s.Emp_No=p.EMP_NO  AND p.generate_salary = 'Y'
INNER JOIN hr_subdepartment d ON d.`SDID`=s.Dept 
INNER JOIN hr_parentdepartment pd ON pd.`PDID`=d.`ParentID`
INNER JOIN hr_city hc ON p.`P_CITY_CODE` = hc.Code 
INNER JOIN `hr_employeelocationdetails` el ON el.`Emp_No`=p.`EMP_NO`  and el.`ToDate` IS NULL
LEFT JOIN  lcs_setup.`locations` l ON l.`LocationID`= el.`LocationId`
LEFT JOIN hr_salaryvouchers_status hss ON s.Emp_No = hss.emp_no AND s.SalaryYear=hss.year AND s.SalaryMonth=hss.month
 WHERE s.Salaryyear=@year AND s.Salarymonth=@month AND s.amount_cash <> 0 
And p.Istemperory In (1,2)
and hc.code=P_CITY_CODE
/*AND el.`LocationId` IN(
    SELECT
        elul.`LocationId`
    FROM `hr_employeelocationdetails` elul
    INNER JOIN lcs_setup.`locations` l ON l.`LocationID` = elul.`LocationId`
    INNER JOIN lcs_hr.`hr_city` hc ON hc.BranchLocation = l.LocationID
    WHERE hc.`Code` = @cityID
      AND elul.`ToDate` IS NULL)*/


And p.`IsExecutive` = {(StateHelper.user_role == "023" ? "1" : "0")}
-- AND p.Emp_WalletNumber IS NULL 

");

			if (ddlCity.SelectedValue != "00" && !string.IsNullOrEmpty(ddlCity.SelectedValue))
			{
				sqlQuery.Append(" AND p.`P_CITY_CODE`=@cityID ");


				//sqlQuery.Append(" and dept In(Select  s.`SDID` from  `hr_subdepartment` s  where s.`IsDeleted`=0)");

				//sqlQuery.Append(" AND d.`ParentID`In(SELECT p.`PDID`  FROM `hr_parentdepartment` p WHERE p.`IsDeleted`=0) ");
			}


			sqlQuery.Append(@" order by Emp_No, route asc;SELECT d.SalaryYear AS YEAR, d.SalaryMonth AS MONTH, d.emp_no,
d.Description, d.Amount, d.Deduction_Type, d.type, d.Allow_Code, d.glcode FROM hr_salaryprocessed_dtl d 
INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=d.SalaryYear AND h.SalaryMonth=d.SalaryMonth AND h.Emp_No=d.emp_no 
INNER JOIN hr_subdepartment sd ON sd.`SDID`= h.`Dept`
INNER JOIN hr_employeepersonaldetail p ON p.`EMP_NO`= h.`Emp_No`
WHERE h.SalaryYear =@year
AND h.SalaryMonth = @month AND  d.Description NOT IN ('Commission','COD','DLD','Domestic Cash','Domestic Credit','Local Cash','Local Credit','DomesticDelivery','INTL','Stickers-Domestic','Stickers-Local') ");
			if (dept.Checked)
			{
				if (ddlCity.SelectedValue != "00" && !string.IsNullOrEmpty(ddlCity.SelectedValue))
				{
					sqlQuery.Append(" AND p.`P_CITY_CODE`=@cityID ");
				}
				if (ddlDepartments.SelectedValue != "0")
				{
					sqlQuery.Append(" and h.`Dept`=@dept");
				}
				if (ddlPdept.SelectedValue != "0")
				{
					sqlQuery.Append(" AND sd.`ParentID`=@PDID ");
				}
			}
			else
			{
				sqlQuery.Append(" and h.Emp_No=@Emp_No");
			}
			sqlQuery.Append(@" ORDER BY d.emp_no, d.Type DESC;");
			/*SELECT d.SalaryYear as year, d.SalaryMonth as month, d.emp_no, d.Description, d.Amount, d.Deduction_Type, d.type, d.Allow_Code, d.glcode FROM hr_salaryprocessed_dtl d INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=d.SalaryYear AND h.SalaryMonth=d.SalaryMonth AND h.Emp_No=d.emp_no WHERE h.SalaryYear =@year
AND h.SalaryMonth = @month AND d.type='A' AND LEFT(d.Description,9) <> 'Allowance' */

			// commission break-up
			sqlQuery.Append(@" SELECT * FROM ( 
 SELECT h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'Domestic Credit' AS  Description ,
 hc.DOM_CREDIT AS Amount FROM hr_commissionprocess hc 
 INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=hc.Year AND h.SalaryMonth=hc.Month AND h.Emp_No=hc.emp_no
 INNER JOIN hr_subdepartment sd ON sd.`SDID`=h.`Dept`
 INNER JOIN hr_employeepersonaldetail p ON  p.`EMP_NO`=h.`Emp_No`
 WHERE h.SalaryYear =@year AND h.SalaryMonth = @month");
			if (dept.Checked)
			{
				if (ddlCity.SelectedValue != "00" && !string.IsNullOrEmpty(ddlCity.SelectedValue))
				{
					sqlQuery.Append(" AND p.`P_CITY_CODE`=@cityID ");
				}
				if (ddlDepartments.SelectedValue != "0")
				{
					sqlQuery.Append(" and h.`Dept`=@dept");
				}
				if (ddlPdept.SelectedValue != "0")
				{
					sqlQuery.Append(" AND sd.`ParentID`=@PDID ");
				}
			}
			else
			{
				sqlQuery.Append(" and h.Emp_No=@Emp_No");
			}
			sqlQuery.Append(@" UNION ALL SELECT h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'Local Credit' AS  Description , hc.LOCAL_CREDIT AS Amount FROM hr_commissionprocess hc 
 INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=hc.Year AND h.SalaryMonth=hc.Month AND h.Emp_No=hc.emp_no
 INNER JOIN hr_subdepartment sd ON sd.`SDID`=h.`Dept`
 INNER JOIN hr_employeepersonaldetail p ON p.`EMP_NO`=h.`Emp_No`
 WHERE h.SalaryYear =@year AND h.SalaryMonth = @month");
			if (dept.Checked)
			{
				if (ddlCity.SelectedValue != "00" && !string.IsNullOrEmpty(ddlCity.SelectedValue))
				{
					sqlQuery.Append(" AND p.`P_CITY_CODE`=@cityID ");
				}
				if (ddlDepartments.SelectedValue != "0")
				{
					sqlQuery.Append(" and h.`Dept`=@dept");
				}
				if (ddlPdept.SelectedValue != "0")
				{
					sqlQuery.Append(" AND sd.`ParentID`=@PDID ");
				}
			}
			else
			{
				sqlQuery.Append(" and h.Emp_No=@Emp_No");
			}
			sqlQuery.Append(@" UNION ALL SELECT h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'Express Delivery Incentive' AS  Description ,
(hc.LOCAL_DLD +  hc.DomesticDelivery  + CASE WHEN adj.Amount < 0 THEN adj.Amount ELSE 0 END) AS Amount FROM hr_commissionprocess hc 
 INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=hc.Year AND h.SalaryMonth=hc.Month AND h.Emp_No=hc.emp_no
 INNER JOIN hr_subdepartment sd ON sd.`SDID` = h.`Dept`
 INNER JOIN hr_employeepersonaldetail p ON p.`EMP_NO`=h.`Emp_No`
 LEFT JOIN lcs_hr.hr_empcommadjdtl adj ON p.`EMP_NO`=adj.Emp_No AND adj.Year =@year AND adj.Month = @month AND adj.Adjusment_Type_id IN (2)
 WHERE h.SalaryYear =@year AND h.SalaryMonth = @month");
			if (dept.Checked)
			{
				if (ddlCity.SelectedValue != "00" && !string.IsNullOrEmpty(ddlCity.SelectedValue))
				{
					sqlQuery.Append(" AND p.`P_CITY_CODE`=@cityID ");
				}
				if (ddlDepartments.SelectedValue != "0")
				{
					sqlQuery.Append(" and h.`Dept`=@dept");
				}
				if (ddlPdept.SelectedValue != "0")
				{
					sqlQuery.Append(" AND sd.`ParentID`=@PDID ");
				}
			}
			else
			{
				sqlQuery.Append(" and h.Emp_No=@Emp_No");
			}
			//		sqlQuery.Append(@" UNION ALL SELECT h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'Domestic Delivery' AS  Description , hc.DomesticDelivery AS Amount FROM hr_commissionprocess hc 
			//INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=hc.Year AND h.SalaryMonth=hc.Month AND h.Emp_No=hc.emp_no
			//INNER JOIN hr_subdepartment sd ON sd.`SDID`=h.`Dept`
			//INNER JOIN hr_employeepersonaldetail p ON p.`EMP_NO`=h.`Emp_No`
			//WHERE h.SalaryYear =@year AND h.SalaryMonth = @month");
			//		if (dept.Checked)
			//		{
			//			if (ddlCity.SelectedValue != "00" && !string.IsNullOrEmpty(ddlCity.SelectedValue))
			//			{
			//				sqlQuery.Append(" AND p.`P_CITY_CODE`=@cityID ");
			//			}
			//			if (ddlDepartments.SelectedValue != "0")
			//			{
			//				sqlQuery.Append(" and h.`Dept`=@dept");
			//			}
			//			if (ddlPdept.SelectedValue != "0")
			//			{
			//				sqlQuery.Append(" AND sd.`ParentID`=@PDID ");
			//			}
			//		}
			//		else
			//		{
			//			sqlQuery.Append(" and h.Emp_No=@Emp_No");
			//		}
			sqlQuery.Append(@" UNION ALL SELECT h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'International Credit' AS  Description , hc.INTL_CREDIT AS Amount FROM hr_commissionprocess hc 
 INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=hc.Year AND h.SalaryMonth=hc.Month AND h.Emp_No=hc.emp_no
 INNER JOIN hr_subdepartment sd ON sd.`SDID`=h.`Dept`
 INNER JOIN hr_employeepersonaldetail p ON p.`EMP_NO`=h.`Emp_No`
 WHERE h.SalaryYear =@year AND h.SalaryMonth = @month");
			if (dept.Checked)
			{
				if (ddlCity.SelectedValue != "00" && !string.IsNullOrEmpty(ddlCity.SelectedValue))
				{
					sqlQuery.Append(" AND p.`P_CITY_CODE`=@cityID ");
				}
				if (ddlDepartments.SelectedValue != "0")
				{
					sqlQuery.Append(" and h.`Dept`=@dept");
				}
				if (ddlPdept.SelectedValue != "0")
				{
					sqlQuery.Append(" AND sd.`ParentID`=@PDID ");
				}
			}
			else
			{
				sqlQuery.Append(" and h.Emp_No=@Emp_No");
			}
			/* sqlQuery.Append(@" UNION ALL SELECT h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'Porter' AS  Description , hc.Porter AS Amount FROM hr_commissionprocess hc 
  INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=hc.Year AND h.SalaryMonth=hc.Month AND h.Emp_No=hc.emp_no
  WHERE h.SalaryYear =@year AND h.SalaryMonth = @month");
             if (dept.Checked)
             {
                 sqlQuery.Append(" and h.dept=@dept");
             }
             else
             {
                 sqlQuery.Append(" and h.Emp_No=@Emp_No");
             }*/
			sqlQuery.Append(@" UNION ALL SELECT h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'E-Commerce Delivery Incentive' AS  Description , hc.COD AS Amount FROM hr_commissionprocess hc 
 INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=hc.Year AND h.SalaryMonth=hc.Month AND h.Emp_No=hc.emp_no
 INNER JOIN hr_subdepartment sd ON sd.`SDID`=h.`Dept`
 INNER JOIN hr_employeepersonaldetail p ON p.`EMP_NO`=h.`Emp_No`
 WHERE h.SalaryYear =@year AND h.SalaryMonth = @month");



			if (dept.Checked)
			{
				if (ddlCity.SelectedValue != "00" && !string.IsNullOrEmpty(ddlCity.SelectedValue))
				{
					sqlQuery.Append(" AND p.`P_CITY_CODE`=@cityID ");
				}
				if (ddlDepartments.SelectedValue != "0")
				{
					sqlQuery.Append(" and h.`Dept`=@dept");
				}
				if (ddlPdept.SelectedValue != "0")
				{
					sqlQuery.Append(" AND sd.`ParentID`=@PDID ");
				}
			}
			else
			{
				sqlQuery.Append(" and h.Emp_No=@Emp_No");
			}
			//           sqlQuery.Append(@" UNION ALL SELECT h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'Overnight' AS  Description , hc.OVERNIGHT AS Amount FROM hr_commissionprocess hc 
			//INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=hc.Year AND h.SalaryMonth=hc.Month AND h.Emp_No=hc.emp_no
			//INNER JOIN hr_subdepartment sd ON sd.`SDID` = h.`Dept`
			//INNER JOIN hr_employeepersonaldetail p ON p.`EMP_NO`=h.`Emp_No`
			//WHERE h.SalaryYear =@year AND h.SalaryMonth = @month");
			//           if (dept.Checked)
			//           {
			//               if (ddlCity.SelectedValue != "00" && !string.IsNullOrEmpty(ddlCity.SelectedValue))
			//               {
			//                   sqlQuery.Append(" AND p.`P_CITY_CODE`=@cityID ");
			//               }
			//               if (ddlDepartments.SelectedValue != "0")
			//               {
			//                   sqlQuery.Append(" and h.`Dept`=@dept");
			//               }
			//               if (ddlPdept.SelectedValue != "0")
			//               {
			//                   sqlQuery.Append(" AND sd.`ParentID`=@PDID ");
			//               }
			//           }
			//           else
			//           {
			//               sqlQuery.Append(" and h.Emp_No=@Emp_No");
			//           }
			//            sqlQuery.Append(@" UNION ALL SELECT h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'Leopards Box' AS  Description , hc.YB1KG + hc.YB2KG + hc.YB5KG + hc.YB10KG + hc.YB15KG + hc.YB25KG AS Amount FROM hr_commissionprocess hc 
			// INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=hc.Year AND h.SalaryMonth=hc.Month AND h.Emp_No=hc.emp_no
			//INNER JOIN hr_subdepartment sd ON sd.sdid =  h.dept
			// INNER JOIN hr_employeepersonaldetail p ON p.`EMP_NO`=h.`Emp_No`
			// WHERE h.SalaryYear =@year AND h.SalaryMonth = @month");
			//            if (dept.Checked)
			//            {
			//                if (ddlCity.SelectedValue != "00" && !string.IsNullOrEmpty(ddlCity.SelectedValue))
			//                {
			//                    sqlQuery.Append(" AND p.`P_CITY_CODE`=@cityID ");
			//                }
			//                if (ddlDepartments.SelectedValue != "0")
			//                {
			//                    sqlQuery.Append(" and h.`Dept`=@dept");
			//                }
			//                if (ddlPdept.SelectedValue != "0")
			//                {
			//                    sqlQuery.Append(" AND sd.`ParentID`=@PDID ");
			//                }
			//            }
			//            else
			//            {
			//                sqlQuery.Append(" and h.Emp_No=@Emp_No");
			//            }
			//           sqlQuery.Append(@" UNION ALL SELECT h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'Flayer' AS  Description , hc.FLAYER AS Amount FROM hr_commissionprocess hc 
			//INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=hc.Year AND h.SalaryMonth=hc.Month AND h.Emp_No=hc.emp_no
			//INNER JOIN hr_subdepartment sd ON sd.`SDID`=h.`Dept`
			//INNER JOIN hr_employeepersonaldetail p ON p.`EMP_NO`= h.`Emp_No`
			//WHERE h.SalaryYear =@year AND h.SalaryMonth = @month");
			//           if (dept.Checked)
			//           {
			//               if (ddlCity.SelectedValue != "00" && !string.IsNullOrEmpty(ddlCity.SelectedValue))
			//               {
			//                   sqlQuery.Append(" AND p.`P_CITY_CODE`=@cityID ");
			//               }
			//               if (ddlDepartments.SelectedValue != "0")
			//               {
			//                   sqlQuery.Append(" and h.`Dept`=@dept");
			//               }
			//               if (ddlPdept.SelectedValue != "0")
			//               {
			//                   sqlQuery.Append(" AND sd.`ParentID`=@PDID ");
			//               }
			//           }
			//           else
			//           {
			//               sqlQuery.Append(" and h.Emp_No=@Emp_No");
			//           }
			//            sqlQuery.Append(@" UNION ALL SELECT h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'Economy' AS  Description , hc.DETAIN AS Amount FROM hr_commissionprocess hc 
			// INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=hc.Year AND h.SalaryMonth=hc.Month AND h.Emp_No=hc.emp_no
			// INNER JOIN hr_subdepartment sd ON sd.`SDID`=h.`Dept`
			//INNER JOIN hr_employeepersonaldetail p ON p.`EMP_NO`=h.`Emp_No`
			// WHERE h.SalaryYear =@year AND h.SalaryMonth = @month");
			//            if (dept.Checked)
			//            {
			//                if (ddlCity.SelectedValue != "00" && !string.IsNullOrEmpty(ddlCity.SelectedValue))
			//                {
			//                    sqlQuery.Append(" AND p.`P_CITY_CODE`=@cityID ");
			//                }
			//                if (ddlDepartments.SelectedValue != "0")
			//                {
			//                    sqlQuery.Append(" and h.`Dept`=@dept");
			//                }
			//                if (ddlPdept.SelectedValue != "0")
			//                {
			//                    sqlQuery.Append(" AND sd.`ParentID`=@PDID ");
			//                }
			//            }
			//            else
			//            {
			//                sqlQuery.Append(" and h.Emp_No=@Emp_No");
			//            }
			//           sqlQuery.Append(@" UNION ALL SELECT h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'Overland Cash Booking' AS  Description , hc.OVERLAND AS Amount FROM hr_commissionprocess hc 
			//INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=hc.Year AND h.SalaryMonth=hc.Month AND h.Emp_No=hc.emp_no
			//INNER JOIN hr_subdepartment sd ON sd.`SDID`=h.`Dept`
			//INNER JOIN hr_employeepersonaldetail p ON p.`EMP_NO`=h.`Emp_No`
			//WHERE h.SalaryYear =@year AND h.SalaryMonth = @month");
			//           if (dept.Checked)
			//           {
			//               if (ddlCity.SelectedValue != "00" && !string.IsNullOrEmpty(ddlCity.SelectedValue))
			//               {
			//                   sqlQuery.Append(" AND p.`P_CITY_CODE`=@cityID ");
			//               }
			//               if (ddlDepartments.SelectedValue != "0")
			//               {
			//                   sqlQuery.Append(" and h.`Dept`=@dept");
			//               }
			//               if (ddlPdept.SelectedValue != "0")
			//               {
			//                   sqlQuery.Append(" AND sd.`ParentID`=@PDID ");
			//               }
			//           }
			//           else
			//           {
			//               sqlQuery.Append(" and h.Emp_No=@Emp_No");
			//           }

			sqlQuery.Append(@" UNION ALL SELECT h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'Prepaid' AS  Description , hc.PREPAID AS Amount FROM hr_commissionprocess hc 
 INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=hc.Year AND h.SalaryMonth=hc.Month AND h.Emp_No=hc.emp_no
 INNER JOIN hr_subdepartment sd ON sd.`SDID`=h.`Dept`
 INNER JOIN hr_employeepersonaldetail p ON p.`EMP_NO`=h.`Emp_No`
 WHERE h.SalaryYear =@year AND h.SalaryMonth = @month");
			if (dept.Checked)
			{
				if (ddlCity.SelectedValue != "00" && !string.IsNullOrEmpty(ddlCity.SelectedValue))
				{
					sqlQuery.Append(" AND p.`P_CITY_CODE`=@cityID ");
				}
				if (ddlDepartments.SelectedValue != "0")
				{
					sqlQuery.Append(" and h.`Dept`=@dept");
				}
				if (ddlPdept.SelectedValue != "0")
				{
					sqlQuery.Append(" AND sd.`ParentID`=@PDID ");
				}
			}
			else
			{
				sqlQuery.Append(" and h.Emp_No=@Emp_No");
			}

			//           sqlQuery.Append(@" UNION ALL SELECT h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'Giftwift' AS  Description , hc.LOVELINE AS Amount FROM hr_commissionprocess hc 
			//INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=hc.Year AND h.SalaryMonth=hc.Month AND h.Emp_No=hc.emp_no
			//INNER JOIN hr_subdepartment sd ON sd.`SDID`= h.`Dept`
			//INNER JOIN hr_employeepersonaldetail p ON p.`EMP_NO` =  h.`Emp_No`
			//WHERE h.SalaryYear =@year AND h.SalaryMonth = @month");
			//           if (dept.Checked)
			//           {
			//              if (ddlCity.SelectedValue != "00" && !string.IsNullOrEmpty(ddlCity.SelectedValue))
			//               {
			//                   sqlQuery.Append(" AND p.`P_CITY_CODE`=@cityID ");
			//               }
			//               if (ddlDepartments.SelectedValue != "0")
			//               {
			//                   sqlQuery.Append(" and h.`Dept`=@dept");
			//               }
			//               if (ddlPdept.SelectedValue != "0")
			//               {
			//                   sqlQuery.Append(" AND sd.`ParentID`=@PDID ");
			//               }
			//           }
			//           else
			//           {
			//               sqlQuery.Append(" and h.Emp_No=@Emp_No");
			//           }
			sqlQuery.Append(@" UNION ALL SELECT h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'International Cash' AS  Description , hc.INTL_CASH AS Amount FROM hr_commissionprocess hc 
 INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=hc.Year AND h.SalaryMonth=hc.Month AND h.Emp_No=hc.emp_no
 INNER JOIN hr_subdepartment sd ON sd.`SDID` = h.`Dept`
 INNER JOIN hr_employeepersonaldetail p ON p.`EMP_NO` = h.`Emp_No`
 WHERE h.SalaryYear =@year AND h.SalaryMonth = @month");
			if (dept.Checked)
			{
				if (ddlCity.SelectedValue != "00" && !string.IsNullOrEmpty(ddlCity.SelectedValue))
				{
					sqlQuery.Append(" AND p.`P_CITY_CODE`=@cityID ");
				}
				if (ddlDepartments.SelectedValue != "0")
				{
					sqlQuery.Append(" and h.`Dept`=@dept");
				}
				if (ddlPdept.SelectedValue != "0")
				{
					sqlQuery.Append(" AND sd.`ParentID`=@PDID ");
				}
			}
			else
			{
				sqlQuery.Append(" and h.Emp_No=@Emp_No");
			}

			sqlQuery.Append(@" UNION ALL SELECT h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'Overland Credit Booking' AS  Description , hc.OLE_Credit_Booking AS Amount FROM hr_commissionprocess hc 
 INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=hc.Year AND h.SalaryMonth=hc.Month AND h.Emp_No=hc.emp_no
 INNER JOIN hr_subdepartment sd ON sd.`SDID` = h.`Dept`
 INNER JOIN hr_employeepersonaldetail p ON p.`EMP_NO` = h.`Emp_No`
 WHERE h.SalaryYear =@year AND h.SalaryMonth = @month");
			if (dept.Checked)
			{
				if (ddlCity.SelectedValue != "00" && !string.IsNullOrEmpty(ddlCity.SelectedValue))
				{
					sqlQuery.Append(" AND p.`P_CITY_CODE`=@cityID ");
				}
				if (ddlDepartments.SelectedValue != "0")
				{
					sqlQuery.Append(" and h.`Dept`=@dept");
				}
				if (ddlPdept.SelectedValue != "0")
				{
					sqlQuery.Append(" AND sd.`ParentID`=@PDID ");
				}
			}
			else
			{
				sqlQuery.Append(" and h.Emp_No=@Emp_No");
			}

			sqlQuery.Append(@" UNION ALL SELECT h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'OLE Shipment Processing Incentive' AS  Description , (hc.OLE_Dispatch_Proper + hc.OLE_Transit_Dispatch + hc.OLE_Delivery_OPS) AS Amount FROM hr_commissionprocess hc 
 INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=hc.Year AND h.SalaryMonth=hc.Month AND h.Emp_No=hc.emp_no
 INNER JOIN hr_subdepartment sd ON sd.`SDID` = h.`Dept`
INNER JOIN hr_employeepersonaldetail p ON p.`EMP_NO` = h.`Emp_No`
 WHERE h.SalaryYear =@year AND h.SalaryMonth = @month");
			if (dept.Checked)
			{
				if (ddlCity.SelectedValue != "00" && !string.IsNullOrEmpty(ddlCity.SelectedValue))
				{
					sqlQuery.Append(" AND p.`P_CITY_CODE`=@cityID ");
				}
				if (ddlDepartments.SelectedValue != "0")
				{
					sqlQuery.Append(" and h.`Dept`=@dept");
				}
				if (ddlPdept.SelectedValue != "0")
				{
					sqlQuery.Append(" AND sd.`ParentID`=@PDID ");
				}
			}
			else
			{
				sqlQuery.Append(" and h.Emp_No=@Emp_No");
			}

			//			sqlQuery.Append(@" UNION ALL SELECT h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'Overland Transit Dispatch' AS  Description , hc.OLE_Transit_Dispatch AS Amount FROM hr_commissionprocess hc 
			// INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=hc.Year AND h.SalaryMonth=hc.Month AND h.Emp_No=hc.emp_no
			// INNER JOIN hr_subdepartment sd ON sd.`SDID` = h.`Dept`
			//INNER JOIN hr_employeepersonaldetail p ON p.`EMP_NO` = h.`Emp_No`
			// WHERE h.SalaryYear =@year AND h.SalaryMonth = @month");
			//			if (dept.Checked)
			//			{
			//				if (ddlCity.SelectedValue != "00" && !string.IsNullOrEmpty(ddlCity.SelectedValue))
			//				{
			//					sqlQuery.Append(" AND p.`P_CITY_CODE`=@cityID ");
			//				}
			//				if (ddlDepartments.SelectedValue != "0")
			//				{
			//					sqlQuery.Append(" and h.`Dept`=@dept");
			//				}
			//				if (ddlPdept.SelectedValue != "0")
			//				{
			//					sqlQuery.Append(" AND sd.`ParentID`=@PDID ");
			//				}
			//			}
			//			else
			//			{
			//				sqlQuery.Append(" and h.Emp_No=@Emp_No");
			//			}

			//		sqlQuery.Append(@" UNION ALL SELECT h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'Overland Dest Arrival' AS  Description , hc.OLE_Delivery_OPS AS Amount FROM hr_commissionprocess hc 
			//INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=hc.Year AND h.SalaryMonth=hc.Month AND h.Emp_No=hc.emp_no
			//INNER JOIN hr_subdepartment sd  ON sd.`SDID` = h.`Dept`
			//INNER JOIN hr_employeepersonaldetail p ON p.`EMP_NO`= h.`Emp_No`
			//WHERE h.SalaryYear =@year AND h.SalaryMonth = @month");
			//		if (dept.Checked)
			//		{
			//			if (ddlCity.SelectedValue != "00" && !string.IsNullOrEmpty(ddlCity.SelectedValue))
			//			{
			//				sqlQuery.Append(" AND p.`P_CITY_CODE`=@cityID ");
			//			}
			//			if (ddlDepartments.SelectedValue != "0")
			//			{
			//				sqlQuery.Append(" and h.`Dept`=@dept");
			//			}
			//			if (ddlPdept.SelectedValue != "0")
			//			{
			//				sqlQuery.Append(" AND sd.`ParentID`=@PDID ");
			//			}
			//		}
			//		else
			//		{
			//			sqlQuery.Append(" and h.Emp_No=@Emp_No");
			//		}

			//           sqlQuery.Append(@" UNION ALL SELECT h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'Overland Delivery' AS  Description , hc.OLE_Delivery AS Amount FROM hr_commissionprocess hc 
			//INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=hc.Year AND h.SalaryMonth=hc.Month AND h.Emp_No=hc.emp_no
			//INNER JOIN hr_subdepartment sd ON sd.`SDID` = h.`Dept`
			//INNER JOIN hr_employeepersonaldetail p ON p.`EMP_NO` = h.`Emp_No`
			//WHERE h.SalaryYear =@year AND h.SalaryMonth = @month");
			//           if (dept.Checked)
			//           {
			//               if (ddlCity.SelectedValue != "00" && !string.IsNullOrEmpty(ddlCity.SelectedValue))
			//               {
			//                   sqlQuery.Append(" AND p.`P_CITY_CODE`=@cityID ");
			//               }
			//               if (ddlDepartments.SelectedValue != "0")
			//               {
			//                   sqlQuery.Append(" and h.`Dept`=@dept");
			//               }
			//               if (ddlPdept.SelectedValue != "0")
			//               {
			//                   sqlQuery.Append(" AND sd.`ParentID`=@PDID ");
			//               }
			//           }
			//           else
			//           {
			//               sqlQuery.Append(" and h.Emp_No=@Emp_No");
			//           }

			//           sqlQuery.Append(@" UNION ALL 
			//SELECT  h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'MOFA_OTO' AS  Description , hc.`MOFA_OTO` AS Amount
			//FROM hr_commissionprocess hc 
			//INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=hc.Year AND h.SalaryMonth=hc.Month AND h.Emp_No=hc.emp_no
			//INNER JOIN hr_subdepartment sd ON sd.`SDID` = h.`Dept`
			//INNER JOIN hr_employeepersonaldetail p ON p.`EMP_NO` = h.`Emp_No`
			//WHERE h.SalaryYear =@year AND h.SalaryMonth = @month");
			//           if (dept.Checked)
			//           {
			//               if (ddlCity.SelectedValue != "00" && !string.IsNullOrEmpty(ddlCity.SelectedValue))
			//               {
			//                   sqlQuery.Append(" AND p.`P_CITY_CODE`=@cityID ");
			//               }
			//               if (ddlDepartments.SelectedValue != "0")
			//               {
			//                   sqlQuery.Append(" and h.`Dept`=@dept");
			//               }
			//               if (ddlPdept.SelectedValue != "0")
			//               {
			//                   sqlQuery.Append(" AND sd.`ParentID`=@PDID ");
			//               }
			//           }
			//           else
			//           {
			//               sqlQuery.Append(" and h.Emp_No=@Emp_No");
			//           }

			//           sqlQuery.Append(@" UNION ALL
			//SELECT  h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'MOFA_OTD' AS  Description , hc.`MOFA_OTD` AS Amount
			//FROM hr_commissionprocess hc 
			//INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=hc.Year AND h.SalaryMonth=hc.Month AND h.Emp_No=hc.emp_no
			//INNER JOIN hr_subdepartment sd ON sd.`SDID` = h.`Dept`
			//INNER JOIN hr_employeepersonaldetail p ON p.`EMP_NO` = h.`Emp_No`
			//WHERE h.SalaryYear =@year AND h.SalaryMonth = @month
			//");

			//           if (dept.Checked)
			//           {
			//               if (ddlCity.SelectedValue != "00" && !string.IsNullOrEmpty(ddlCity.SelectedValue))
			//               {
			//                   sqlQuery.Append(" AND p.`P_CITY_CODE`=@cityID ");
			//               }
			//               if (ddlDepartments.SelectedValue != "0")
			//               {
			//                   sqlQuery.Append(" and h.`Dept`=@dept");
			//               }
			//               if (ddlPdept.SelectedValue != "0")
			//               {
			//                   sqlQuery.Append(" AND sd.`ParentID`=@PDID ");
			//               }
			//           }
			//           else
			//           {
			//               sqlQuery.Append(" and h.Emp_No=@Emp_No");
			//           }


			sqlQuery.Append(@" UNION ALL
 SELECT  h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'RMS_Cod_Booking' AS  Description , hc.`Rms_Cod_Booking` AS Amount
 FROM hr_commissionprocess hc 
 INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=hc.Year AND h.SalaryMonth=hc.Month AND h.Emp_No=hc.emp_no
 INNER JOIN hr_subdepartment sd ON sd.`SDID` = h.`Dept`
 INNER JOIN hr_employeepersonaldetail p ON p.`EMP_NO` = h.`Emp_No`
 WHERE h.SalaryYear =@year AND h.SalaryMonth = @month
 ");
			if (dept.Checked)
			{
				if (ddlCity.SelectedValue != "00" && !string.IsNullOrEmpty(ddlCity.SelectedValue))
				{
					sqlQuery.Append(" AND p.`P_CITY_CODE`=@cityID ");
				}
				if (ddlDepartments.SelectedValue != "0")
				{
					sqlQuery.Append(" and h.`Dept`=@dept");
				}
				if (ddlPdept.SelectedValue != "0")
				{
					sqlQuery.Append(" AND sd.`ParentID`=@PDID ");
				}
			}
			else
			{
				sqlQuery.Append(" and h.Emp_No=@Emp_No");
			}

			//            sqlQuery.Append(@" UNION ALL
			// SELECT  h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'RBI Incentive' AS  Description , 
			//(hc.`CEB_UpTo_2Kg`+hc.`CEB_Above_2Kg`+hc.`Cor_Economy_Booking`+hc.`Cor_Ole_Booking`+hc.`CASH_EXP_BKG_UpTo_2Kg`+hc.`CASH_EXP_BKG_Above_2Kg`+
			//hc.`CASH_Leop_BOX_Above_2Kg`  + hc.`CASH_Economy_Booking` + hc.`CASH_OLE_Booking`) AS Amount
			// FROM hr_commissionprocess hc 
			// INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=hc.Year AND h.SalaryMonth=hc.Month AND h.Emp_No=hc.emp_no
			// INNER JOIN hr_subdepartment sd ON sd.`SDID` = h.`Dept`
			// INNER JOIN hr_employeepersonaldetail p ON p.`EMP_NO` = h.`Emp_No`
			// WHERE h.SalaryYear =@year AND h.SalaryMonth = @month
			// ");

			sqlQuery.Append(@" UNION ALL
 SELECT  h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'RBI Pickup Incentive' AS  Description , 
(hc.`CEB_Upto_2KG_Exis`+hc.`CEB_Upto_2KG_New`+hc.`CEB_Above_2Kg_Exis`+hc.`CEB_Above_2Kg_New`+hc.`ECON_Credit_Booking_Exis`+hc.`ECON_Credit_Booking_New`+
hc.`OLE_CORP_Booking_Exis`  + hc.`OLE_CORP_Booking_New` ) AS Amount
 FROM hr_commissionprocess hc 
 INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=hc.Year AND h.SalaryMonth=hc.Month AND h.Emp_No=hc.emp_no
 INNER JOIN hr_subdepartment sd ON sd.`SDID` = h.`Dept`
 INNER JOIN hr_employeepersonaldetail p ON p.`EMP_NO` = h.`Emp_No`
  -- LEFT JOIN lcs_hr.hr_empcommadjdtl adj ON p.`EMP_NO`=adj.Emp_No AND adj.Year =@year AND adj.Month = @month  AND adj.Adjusment_Type_id IN (1)
 WHERE h.SalaryYear =@year AND h.SalaryMonth = @month
 ");

			if (dept.Checked)
			{
				if (ddlCity.SelectedValue != "00" && !string.IsNullOrEmpty(ddlCity.SelectedValue))
				{
					sqlQuery.Append(" AND p.`P_CITY_CODE`=@cityID ");
				}
				if (ddlDepartments.SelectedValue != "0")
				{
					sqlQuery.Append(" and h.`Dept`=@dept");
				}
				if (ddlPdept.SelectedValue != "0")
				{
					sqlQuery.Append(" AND sd.`ParentID`=@PDID ");
				}
			}
			else
			{
				sqlQuery.Append(" and h.Emp_No=@Emp_No");
			}


			// insurance Com
			//            sqlQuery.Append(@" UNION ALL
			//  SELECT  h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'Insurance Comission' AS  Description , 
			//(hc.Insurance_Com) AS Amount
			// FROM hr_commissionprocess hc 
			// INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=hc.Year AND h.SalaryMonth=hc.Month AND h.Emp_No=hc.emp_no
			// INNER JOIN hr_subdepartment sd ON sd.`SDID` = h.`Dept`
			// INNER JOIN hr_employeepersonaldetail p ON p.`EMP_NO` = h.`Emp_No`
			// WHERE h.SalaryYear =@year AND h.SalaryMonth = @month
			// ");

			//            if (dept.Checked)
			//            {
			//                if (ddlCity.SelectedValue != "00" && !string.IsNullOrEmpty(ddlCity.SelectedValue))
			//                {
			//                    sqlQuery.Append(" AND p.`P_CITY_CODE`=@cityID ");
			//                }
			//                if (ddlDepartments.SelectedValue != "0")
			//                {
			//                    sqlQuery.Append(" and h.`Dept`=@dept");
			//                }
			//                if (ddlPdept.SelectedValue != "0")
			//                {
			//                    sqlQuery.Append(" AND sd.`ParentID`=@PDID ");
			//                }
			//            }
			//            else
			//            {
			//                sqlQuery.Append(" and h.Emp_No=@Emp_No");
			//            }



			sqlQuery.Append(@" UNION ALL SELECT h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'Minimum Incentive Adjustment' AS  Description , IFNULL(adj.Amount,0) AS Amount 
FROM hr_commissionprocess hc 
 INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=hc.Year AND h.SalaryMonth=hc.Month AND h.Emp_No=hc.emp_no
 INNER JOIN hr_subdepartment sd ON sd.`SDID`= h.`Dept`
 INNER JOIN hr_employeepersonaldetail p ON p.`EMP_NO` = h.`Emp_No`
 LEFT JOIN `hr_empcommadjdtl` adj ON adj.`Emp_No` = hc.`emp_no` AND adj.`Month` = @month AND adj.year = @year  AND adj.Adjusment_Type_id = 0
 WHERE h.SalaryYear =@year AND h.SalaryMonth = @month ");
			if (dept.Checked)
			{
				if (ddlCity.SelectedValue != "00" && !string.IsNullOrEmpty(ddlCity.SelectedValue))
				{
					sqlQuery.Append(" AND p.`P_CITY_CODE`=@cityID ");
				}
				if (ddlDepartments.SelectedValue != "0")
				{
					sqlQuery.Append(" and h.`Dept`=@dept");
				}
				if (ddlPdept.SelectedValue != "0")
				{
					sqlQuery.Append(" AND sd.`ParentID`=@PDID ");
				}
			}
			else
			{
				sqlQuery.Append(" AND h.Emp_No= @Emp_No");
			}

			// Express
			sqlQuery.Append(@" UNION ALL
  SELECT  h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'Express Comission' AS  Description , 
(hc.`YB1KG`+hc.`YB2KG`+hc.`YB5KG`+hc.`YB10KG`+hc.`YB15KG`+hc.`YB25KG`+
hc.`FLAYER`+hc.`DETAIN`+hc.`OVERLAND`+hc.`PREPAID`+hc.`LOVELINE`+hc.`INTL_CASH`+
hc.`AllInOne`+hc.`DocumnetCare`+hc.`MTD`+hc.`VAS`+hc.`IntlDox`+hc.`IntlEconomy`+
hc.`IntlParcel`  + hc.`ONUpto1kg`
+ hc.`ONAbove1kg` 
+ hc.`ONUpto1kgRetailCOD` 
+ hc.`ONAbove1kgRetailCOD` + hc.`EconomyRetail` + hc.`YB1KGRetail` + hc.`YB2KGRetail` 
+ hc.`YB5KGRetail` 
+ hc.`YB10KGRetail` + hc.`YB15KGRetail` + hc.`YB25KGRetail`  + hc.`MyCollect` + hc.`Attestation` + hc.`Insurance_Com` ) AS Amount
 FROM hr_commissionprocess hc 
 INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=hc.Year AND h.SalaryMonth=hc.Month AND h.Emp_No=hc.emp_no
 INNER JOIN hr_subdepartment sd ON sd.`SDID` = h.`Dept`
 INNER JOIN hr_employeepersonaldetail p ON p.`EMP_NO` = h.`Emp_No`
 -- LEFT JOIN lcs_hr.hr_empcommadjdtl adj ON p.`EMP_NO`=adj.Emp_No AND adj.Year = @year AND adj.Month = @month 
 WHERE h.SalaryYear =@year AND h.SalaryMonth = @month
 ");

			if (dept.Checked)
			{
				if (ddlCity.SelectedValue != "00" && !string.IsNullOrEmpty(ddlCity.SelectedValue))
				{
					sqlQuery.Append(" AND p.`P_CITY_CODE`=@cityID ");
				}
				if (ddlDepartments.SelectedValue != "0")
				{
					sqlQuery.Append(" and h.`Dept`=@dept");
				}
				if (ddlPdept.SelectedValue != "0")
				{
					sqlQuery.Append(" AND sd.`ParentID`=@PDID ");
				}
			}
			else
			{
				sqlQuery.Append(" and h.Emp_No=@Emp_No");
			}

			// Project
			sqlQuery.Append(@" UNION ALL
  SELECT  h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'Project Comission' AS  Description , 
(hc.`Project_Local_Exis`+hc.`Project_Local_New`+hc.`Project_Domestic_Exis`+hc.`Project_Domestic_New`) AS Amount
 FROM hr_commissionprocess hc 
 INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=hc.Year AND h.SalaryMonth=hc.Month AND h.Emp_No=hc.emp_no
 INNER JOIN hr_subdepartment sd ON sd.`SDID` = h.`Dept`
 INNER JOIN hr_employeepersonaldetail p ON p.`EMP_NO` = h.`Emp_No`
 WHERE h.SalaryYear =@year AND h.SalaryMonth = @month
 ");

			if (dept.Checked)
			{
				if (ddlCity.SelectedValue != "00" && !string.IsNullOrEmpty(ddlCity.SelectedValue))
				{
					sqlQuery.Append(" AND p.`P_CITY_CODE`=@cityID ");
				}
				if (ddlDepartments.SelectedValue != "0")
				{
					sqlQuery.Append(" and h.`Dept`=@dept");
				}
				if (ddlPdept.SelectedValue != "0")
				{
					sqlQuery.Append(" AND sd.`ParentID`=@PDID ");
				}
			}
			else
			{
				sqlQuery.Append(" and h.Emp_No=@Emp_No");
			}

			// VAS 
			sqlQuery.Append(@" UNION ALL
  SELECT  h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'VAS / Special Delivery Incentive' AS  Description , 
(hc.`Credit_Debit_Card`+hc.`ECommerce_Zero_COD`+hc.`Passport`+hc.`CNIC_Card` ) AS Amount
 FROM hr_commissionprocess hc 
 INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=hc.Year AND h.SalaryMonth=hc.Month AND h.Emp_No=hc.emp_no
 INNER JOIN hr_subdepartment sd ON sd.`SDID` = h.`Dept`
 INNER JOIN hr_employeepersonaldetail p ON p.`EMP_NO` = h.`Emp_No`
 WHERE h.SalaryYear =@year AND h.SalaryMonth = @month
 ");

			if (dept.Checked)
			{
				if (ddlCity.SelectedValue != "00" && !string.IsNullOrEmpty(ddlCity.SelectedValue))
				{
					sqlQuery.Append(" AND p.`P_CITY_CODE`=@cityID ");
				}
				if (ddlDepartments.SelectedValue != "0")
				{
					sqlQuery.Append(" and h.`Dept`=@dept");
				}
				if (ddlPdept.SelectedValue != "0")
				{
					sqlQuery.Append(" AND sd.`ParentID`=@PDID ");
				}
			}
			else
			{
				sqlQuery.Append(" and h.Emp_No=@Emp_No");
			}

			// Return COD
			sqlQuery.Append(@" UNION ALL
  SELECT  h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'ECom Return Shipment Delivery Incentive' AS  Description , 
(hc.`Return_E_Com` ) AS Amount
 FROM hr_commissionprocess hc 
 INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=hc.Year AND h.SalaryMonth=hc.Month AND h.Emp_No=hc.emp_no
 INNER JOIN hr_subdepartment sd ON sd.`SDID` = h.`Dept`
 INNER JOIN hr_employeepersonaldetail p ON p.`EMP_NO` = h.`Emp_No`
 WHERE h.SalaryYear =@year AND h.SalaryMonth = @month
 ");

			if (dept.Checked)
			{
				if (ddlCity.SelectedValue != "00" && !string.IsNullOrEmpty(ddlCity.SelectedValue))
				{
					sqlQuery.Append(" AND p.`P_CITY_CODE`=@cityID ");
				}
				if (ddlDepartments.SelectedValue != "0")
				{
					sqlQuery.Append(" and h.`Dept`=@dept");
				}
				if (ddlPdept.SelectedValue != "0")
				{
					sqlQuery.Append(" AND sd.`ParentID`=@PDID ");
				}
			}
			else
			{
				sqlQuery.Append(" and h.Emp_No=@Emp_No");
			}


			// COD Pickup
			sqlQuery.Append(@" UNION ALL
  SELECT  h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'ECommerce Pickup Incentive' AS  Description , 
(hc.`Pickup_Leopard` ) AS Amount
 FROM hr_commissionprocess hc 
 INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=hc.Year AND h.SalaryMonth=hc.Month AND h.Emp_No=hc.emp_no
 INNER JOIN hr_subdepartment sd ON sd.`SDID` = h.`Dept`
 INNER JOIN hr_employeepersonaldetail p ON p.`EMP_NO` = h.`Emp_No`
 WHERE h.SalaryYear =@year AND h.SalaryMonth = @month
 ");

			if (dept.Checked)
			{
				if (ddlCity.SelectedValue != "00" && !string.IsNullOrEmpty(ddlCity.SelectedValue))
				{
					sqlQuery.Append(" AND p.`P_CITY_CODE`=@cityID ");
				}
				if (ddlDepartments.SelectedValue != "0")
				{
					sqlQuery.Append(" and h.`Dept`=@dept");
				}
				if (ddlPdept.SelectedValue != "0")
				{
					sqlQuery.Append(" AND sd.`ParentID`=@PDID ");
				}
			}
			else
			{
				sqlQuery.Append(" and h.Emp_No=@Emp_No ");
			}

			sqlQuery.Append(@"  UNION ALL SELECT h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'ECommerce Shipment - 1st Attempt Bonus' AS  Description , hc.Cod_Bonus AS Amount  FROM hr_commissionprocess hc 
 INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=hc.Year AND h.SalaryMonth=hc.Month AND h.Emp_No=hc.emp_no
 INNER JOIN hr_subdepartment sd ON sd.`SDID` = h.`Dept`
 INNER JOIN hr_employeepersonaldetail p ON p.`EMP_NO` = h.`Emp_No`
 WHERE h.SalaryYear =@year AND h.SalaryMonth = @month 

");
			if (dept.Checked)
			{
				if (ddlCity.SelectedValue != "00" && !string.IsNullOrEmpty(ddlCity.SelectedValue))
				{
					sqlQuery.Append(" AND p.`P_CITY_CODE`=@cityID ");
				}
				if (ddlDepartments.SelectedValue != "0")
				{
					sqlQuery.Append(" and h.`Dept`=@dept");
				}
				if (ddlPdept.SelectedValue != "0")
				{
					sqlQuery.Append(" AND sd.`ParentID`=@PDID ");
				}
			}
			else
			{
				sqlQuery.Append(" and h.Emp_No=@Emp_No");
			}




			//OLE
			sqlQuery.Append(@" UNION ALL SELECT h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'Overland Delivery Incentive' AS  Description , ole.ole_delivery AS Amount FROM hr_commissionprocess ole 
 INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=ole.Year AND h.SalaryMonth=ole.Month AND h.Emp_No=ole.emp_no
 INNER JOIN hr_subdepartment sd ON sd.`SDID`=h.`Dept`
 INNER JOIN hr_employeepersonaldetail p ON p.`EMP_NO`=h.`Emp_No`
 WHERE h.SalaryYear =@year AND h.SalaryMonth = @month");
			if (dept.Checked)
			{
				if (ddlCity.SelectedValue != "00" && !string.IsNullOrEmpty(ddlCity.SelectedValue))
				{
					sqlQuery.Append(" AND p.`P_CITY_CODE`=@cityID ");
				}
				if (ddlDepartments.SelectedValue != "0")
				{
					sqlQuery.Append(" and h.`Dept`=@dept");
				}
				if (ddlPdept.SelectedValue != "0")
				{
					sqlQuery.Append(" AND sd.`ParentID`=@PDID ");
				}
			}
			else
			{
				sqlQuery.Append(" and h.Emp_No=@Emp_No");
			}

			sqlQuery.Append(@" UNION ALL SELECT h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'Sorter Incentive' AS  Description , extra.Value AS Amount FROM hr_employeeextras extra 
 INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=extra.Year AND h.SalaryMonth=extra.Month AND h.Emp_No=extra.emp_no
 INNER JOIN hr_subdepartment sd ON sd.`SDID`=h.`Dept`
 INNER JOIN hr_employeepersonaldetail p ON p.`EMP_NO`=h.`Emp_No`
 WHERE h.SalaryYear =@year AND h.SalaryMonth = @month AND  extra.comments like ('%Sorter%')");
			if (dept.Checked)
			{
				if (ddlCity.SelectedValue != "00" && !string.IsNullOrEmpty(ddlCity.SelectedValue))
				{
					sqlQuery.Append(" AND p.`P_CITY_CODE`=@cityID ");
				}
				if (ddlDepartments.SelectedValue != "0")
				{
					sqlQuery.Append(" and h.`Dept`=@dept");
				}
				if (ddlPdept.SelectedValue != "0")
				{
					sqlQuery.Append(" AND sd.`ParentID`=@PDID ");
				}
			}
			else
			{
				sqlQuery.Append(" and h.Emp_No=@Emp_No");
			}


			sqlQuery.Append(" GROUP BY h.`Emp_No`) AS xb WHERE Amount > 0 ORDER BY emp_no,Description   DESC;");

			List<MySqlParameter> _parameters = new List<MySqlParameter>();
			_parameters.Add(new MySqlParameter("@month", int.Parse(ddlMonth.SelectedValue)));
			_parameters.Add(new MySqlParameter("@year", int.Parse(ddlYear.SelectedValue)));
			if (temp.Checked)
			{

				_parameters.Add(new MySqlParameter("@cityID", ddlCity.SelectedValue));

			}






			DataSet _fetchedData = DAL.ExecuteDataset(DAL.GetConnection(), CommandType.Text, sqlQuery.ToString(), _parameters.ToArray());

			if (_fetchedData != null)
			{
				if (_fetchedData.Tables[0].Rows.Count > 0)
				{
					string cour_dept = "";
					cour_dept = _fetchedData.Tables[0].Rows[0]["dept"].ToString();
					cour_dept = DAL.ExecuteScalar(DAL.GetConnection(), CommandType.Text, "SELECT hd.Courier_dept  FROM `hr_subdepartment` hd WHERE hd.SDID='" + cour_dept + "'").ToString();

					/*  if (dept.Checked)
					  {
						  _fetchedData.Tables[0].AsEnumerable().Where(r => r.Field<string>("status") == "DUPLICATE" && !(new List<string> { "112", "119","125" }.Contains(StateHelper.userid))).ToList().ForEach(row => row.Delete());
						  _fetchedData.Tables[0].AcceptChanges();
						  if (_fetchedData.Tables[0].Rows.Count==0)
						  {
							  throw new ArgumentException("you are not authorized  to print duplicate vouchers.");
						  }


					  }
					  else
					  {
						  bool isPrint = _fetchedData.Tables[0].Rows[0]["status"].ToString() == "DUPLICATE" ? true : false;

						  if (isPrint && !(new List<string> { "112", "119", "125" }.Contains(StateHelper.userid)))
						  {
							  throw new ArgumentException("you are not authorized  to print duplicate voucher.");
						  }
					  }
					*/





					DataTable dt = _fetchedData.Tables[0].Copy();


					if (cour_dept == "Y")
					{
						ReportsClass rptClass = new ReportsClass(
		   _fetchedData.Tables[0].Copy(),
								   @"Rpts\Salaryslip_courier.rpt",
		   "Expense Voucher",
		   "Leopards Courier Service Pvt. Ltd",
		   (Export)ddlExport.SelectedIndex,

		   Response

		   );
						_fetchedData.Tables.RemoveAt(0);
						_fetchedData.Tables[0].TableName = "Allownces";
						_fetchedData.Tables[1].TableName = "Commissions";
						rptClass.SubReports = _fetchedData;
						if (ddlReceipt.SelectedValue == "1")//Without receipt
						{
							rptClass.SuppressedSections.Add(16);
							//rptClass.MainReport.ReportDefinition.Sections[1].SectionFormat.EnableNewPageAfter = false;
						}
						else
						{
							//rptClass.MainReport.ReportDefinition.Sections[1].SectionFormat.EnableNewPageAfter = true;
						}
						rptClass.PrintReport();
					}
					else
					{
						ReportsClass rptClass = new ReportsClass(
		   _fetchedData.Tables[0].Copy(),
								   @"Rpts\salaryslip.rpt",
		   "Expense Voucher",
		   "Leopards Courier Service Pvt. Ltd",
		   (Export)ddlExport.SelectedIndex,
		   Response
		   );
						_fetchedData.Tables.RemoveAt(0);
						_fetchedData.Tables[0].TableName = "Allownces";
						_fetchedData.Tables[1].TableName = "Commissions";
						rptClass.SubReports = _fetchedData;
						if (ddlReceipt.SelectedValue == "1")//Without receipt
						{
							rptClass.SuppressedSections.Add(16);
							//rptClass.MainReport.ReportDefinition.Sections[1].SectionFormat.EnableNewPageAfter = false;
						}
						else
						{
							//rptClass.MainReport.ReportDefinition.Sections[1].SectionFormat.EnableNewPageAfter = true;
						}
						rptClass.PrintReport();

					}

					//rptClass.PrintReport();
					// DataRow[] dr = dt.Select("status='ORIGINAL'");
					if (dt != null)
					{
						if (dt.Rows.Count > 0)
						{
							using (var con = DAL.GetConnection())
							{
								foreach (DataRow drr in dt.Rows)
								{
									if (drr["status"].ToString() == "ORIGINAL")
									{
										DAL.ExecuteNonQuery(con, CommandType.Text, "INSERT INTO hr_salaryvouchers_status VALUES ('" + ddlYear.SelectedValue + "','" + ddlMonth.SelectedValue + "','" + drr["emp_no"].ToString() + "','DUPLICATE','" + StateHelper.userid + "',@date)", new MySqlParameter("@date", DateTime.Now));
									}
									else
									{
										DAL.ExecuteNonQuery(con, CommandType.Text, "update hr_salaryvouchers_status set Created_Date = CONCAT(Created_Date,'~',NOW()) where emp_no='" + drr["emp_no"].ToString() + "' and year='" + ddlYear.SelectedValue + "' and month='" + ddlMonth.SelectedValue + "'");
									}


								}
							}

						}

					}


				}

				else
				{
					throw new ArgumentException("No Data Found.");
				}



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

			message("Unknown Error", true);
		}

	}







	protected void btnsave_Click(object sender, EventArgs e)
	{
		try
		{

			int recordCount = 0;
			if (temp.Checked)
			{

				TemperoryEmployeePaySlip();

			}


			if (!temp.Checked)
			{
				int result = 0;
				string criteria = "''";
				StringBuilder sqlQuery = new StringBuilder();



				sqlQuery.Append($@"
SELECT   
 s.SalaryYear AS YEAR,
s.SalaryMonth AS MONTH,
s.Emp_No,
GetEmpCode(s.emp_no) emp_code,
p.APPOINT_DATE,
CONCAT(CONCAT(CONVERT(s.SalaryYear,CHAR),CONVERT(s.Salarymonth,CHAR),RIGHT(s.Emp_No,5)),' | ',IFNULL(p.Emp_WalletNumber,'N/A')) voucherno,
GetRouteCodeWithName(s.emp_no) NAME,
GetRoutCode(s.emp_no) route,
Dept,
CONCAT( pd.`PDName` ,'-',d.FullName,' (',hc.FullName,')-',l.`LocationName`) fullname,
SalaryProcessedDate,
Round(p.BasicSalary,0) as BasicSalary,
s.SalaryAdExtraFixed as CashPayment,
WorkedDays,
currentsalary,
AbsentDays,
RAbsentDays,
Absent_amt,
OT_Amount,
PT_Amount,
extra_hours,
extra_hours_amt,
extra_days,
extra_days_amt,
extra_fuel,
extra_fuel_amt,
 extra_amount,
 
-- extra_amount,
Fuel_pday,
Fuel_days,
(SELECT Fuel_Mode FROM `hr_employeefueldetails` WHERE Emp_no = @Emp_No AND ToDate IS NULL) AS Fuel_Mode,
Fuel_Amount,
Fuel_Card_Usage,
FuelCard_Qty_Usage,
CommAmount,
Allowances,
deductions,
Loan,
loan_balance,
Advance,
Tax,
GrossPay,
Total_Deduction,
NetPay,
CashPayment,
amount_bank,
amount_cash,
payment_mode,
s.Comments,IFNULL(hss.status,'ORIGINAL') STATUS,
p.CELL_CONTACT_1 AS ContactNo
FROM hr_salaryprocessed_hdr s 
INNER JOIN hr_employeepersonaldetail p ON s.Emp_No=p.EMP_NO  AND p.generate_salary = 'Y'
INNER JOIN hr_subdepartment d ON d.`SDID`=s.Dept 
INNER JOIN hr_parentdepartment pd ON pd.`PDID`=d.`ParentID`
INNER JOIN hr_city hc ON p.`P_CITY_CODE` = hc.Code 
INNER JOIN `hr_employeelocationdetails` elul ON elul.`Emp_No`=p.`EMP_NO`  and elul.`ToDate` IS NULL
LEFT JOIN  lcs_setup.`locations` l ON l.`LocationID`= elul.`LocationId`
LEFT JOIN hr_salaryvouchers_status hss ON s.Emp_No = hss.emp_no AND s.SalaryYear=hss.year AND s.SalaryMonth=hss.month
 WHERE s.Salaryyear=@year AND s.Salarymonth=@month AND s.amount_cash <> 0 
And p.`IsExecutive` = {(StateHelper.user_role == "023" ? "1" : "0")}
-- AND p.Emp_WalletNumber IS NULL 

");
				//Change By Talha on 30 No 2017 as per Asif Sb, For Voucher Print of Bank Salaried Persons
				//INNER JOIN hr_department d ON d.Code=s.Dept INNER JOIN hr_city hc ON d.city_id = hc.Code LEFT JOIN hr_salaryvouchers_status hss ON s.Emp_No = hss.emp_no AND s.Year=hss.year AND s.Month=hss.month where s.year=@year and s.month=@month and s.amount_cash <> 0");


				if (ddlempmode.SelectedValue != "00")
				{
					sqlQuery.Append(string.Format(@" AND {0} EXISTS(SELECT hrc.Emp_No FROM hr_employeeroutecode hrc WHERE hrc.Emp_No = s.EMP_NO AND hrc.ToDate is NULL ) ", ddlempmode.SelectedValue.Trim() == "01" ? " Not " : ""));

				}
				if (dept.Checked)
				{
					if (!string.IsNullOrEmpty(ddlLocation.SelectedValue) && ddlLocation.SelectedValue != "0")
					{
						sqlQuery.Append(" AND elul.`LocationId`='" + ddlLocation.SelectedValue + "' ");
					}

					if (ddlCity.SelectedValue != "00" && !string.IsNullOrEmpty(ddlCity.SelectedValue))
					{
						sqlQuery.Append(" AND p.`P_CITY_CODE`=@cityID ");
					}

					if (ddlDepartments.SelectedValue != "0")
					{
						sqlQuery.Append(" and dept=@dept");
					}
					if (ddlPdept.SelectedValue != "0")
					{
						sqlQuery.Append(" AND d.`ParentID`=@PDID ");
					}
				}
				else
				{
					sqlQuery.Append(" and s.Emp_No=@Emp_No");
				}

				sqlQuery.Append(@" order by Emp_No, route asc;SELECT d.SalaryYear AS YEAR, d.SalaryMonth AS MONTH, d.emp_no,
d.Description, d.Amount, d.Deduction_Type, d.type, d.Allow_Code, d.glcode FROM hr_salaryprocessed_dtl d 
INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=d.SalaryYear AND h.SalaryMonth=d.SalaryMonth AND h.Emp_No=d.emp_no 
INNER JOIN hr_subdepartment sd ON sd.`SDID`= h.`Dept`
INNER JOIN hr_employeepersonaldetail p ON p.`EMP_NO`= h.`Emp_No`
WHERE h.SalaryYear =@year
AND h.SalaryMonth = @month AND  d.Description NOT IN ('Commission','COD','DLD','Domestic Cash','Domestic Credit','Local Cash','Local Credit','DomesticDelivery','INTL','Stickers-Domestic','Stickers-Local') ");
				if (dept.Checked)
				{
					if (ddlCity.SelectedValue != "00" && !string.IsNullOrEmpty(ddlCity.SelectedValue))
					{
						sqlQuery.Append(" AND p.`P_CITY_CODE`=@cityID ");
					}
					if (ddlDepartments.SelectedValue != "0")
					{
						sqlQuery.Append(" and h.`Dept`=@dept");
					}
					if (ddlPdept.SelectedValue != "0")
					{
						sqlQuery.Append(" AND sd.`ParentID`=@PDID ");
					}
				}
				else
				{
					sqlQuery.Append(" and h.Emp_No=@Emp_No");
				}
				sqlQuery.Append(@" ORDER BY d.emp_no, d.Type DESC;");
				/*SELECT d.SalaryYear as year, d.SalaryMonth as month, d.emp_no, d.Description, d.Amount, d.Deduction_Type, d.type, d.Allow_Code, d.glcode FROM hr_salaryprocessed_dtl d INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=d.SalaryYear AND h.SalaryMonth=d.SalaryMonth AND h.Emp_No=d.emp_no WHERE h.SalaryYear =@year
	AND h.SalaryMonth = @month AND d.type='A' AND LEFT(d.Description,9) <> 'Allowance' */

				// commission break-up
				sqlQuery.Append(@" SELECT * FROM ( 
 SELECT h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'Domestic Credit' AS  Description ,
 hc.DOM_CREDIT AS Amount FROM hr_commissionprocess hc 
 INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=hc.Year AND h.SalaryMonth=hc.Month AND h.Emp_No=hc.emp_no
 INNER JOIN hr_subdepartment sd ON sd.`SDID`=h.`Dept`
 INNER JOIN hr_employeepersonaldetail p ON  p.`EMP_NO`=h.`Emp_No`
 WHERE h.SalaryYear =@year AND h.SalaryMonth = @month");
				if (dept.Checked)
				{
					if (ddlCity.SelectedValue != "00" && !string.IsNullOrEmpty(ddlCity.SelectedValue))
					{
						sqlQuery.Append(" AND p.`P_CITY_CODE`=@cityID ");
					}
					if (ddlDepartments.SelectedValue != "0")
					{
						sqlQuery.Append(" and h.`Dept`=@dept");
					}
					if (ddlPdept.SelectedValue != "0")
					{
						sqlQuery.Append(" AND sd.`ParentID`=@PDID ");
					}
				}
				else
				{
					sqlQuery.Append(" and h.Emp_No=@Emp_No");
				}
				sqlQuery.Append(@" UNION ALL SELECT h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'Local Credit' AS  Description , hc.LOCAL_CREDIT AS Amount FROM hr_commissionprocess hc 
 INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=hc.Year AND h.SalaryMonth=hc.Month AND h.Emp_No=hc.emp_no
 INNER JOIN hr_subdepartment sd ON sd.`SDID`=h.`Dept`
 INNER JOIN hr_employeepersonaldetail p ON p.`EMP_NO`=h.`Emp_No`
 WHERE h.SalaryYear =@year AND h.SalaryMonth = @month");
				if (dept.Checked)
				{
					if (ddlCity.SelectedValue != "00" && !string.IsNullOrEmpty(ddlCity.SelectedValue))
					{
						sqlQuery.Append(" AND p.`P_CITY_CODE`=@cityID ");
					}
					if (ddlDepartments.SelectedValue != "0")
					{
						sqlQuery.Append(" and h.`Dept`=@dept");
					}
					if (ddlPdept.SelectedValue != "0")
					{
						sqlQuery.Append(" AND sd.`ParentID`=@PDID ");
					}
				}
				else
				{
					sqlQuery.Append(" and h.Emp_No=@Emp_No");
				}
				sqlQuery.Append(@" UNION ALL SELECT h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'Express Delivery Incentive' AS  Description ,
(hc.LOCAL_DLD +  hc.DomesticDelivery + CASE WHEN adj.Amount < 0 THEN adj.Amount ELSE 0 END) AS Amount FROM hr_commissionprocess hc 
 INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=hc.Year AND h.SalaryMonth=hc.Month AND h.Emp_No=hc.emp_no
 INNER JOIN hr_subdepartment sd ON sd.`SDID` = h.`Dept`
 INNER JOIN hr_employeepersonaldetail p ON p.`EMP_NO`=h.`Emp_No`
LEFT JOIN lcs_hr.hr_empcommadjdtl adj ON p.`EMP_NO`=adj.Emp_No AND adj.Year =@year AND adj.Month = @month AND adj.Adjusment_Type_id IN (2)
 WHERE h.SalaryYear =@year AND h.SalaryMonth = @month");
				if (dept.Checked)
				{
					if (ddlCity.SelectedValue != "00" && !string.IsNullOrEmpty(ddlCity.SelectedValue))
					{
						sqlQuery.Append(" AND p.`P_CITY_CODE`=@cityID ");
					}
					if (ddlDepartments.SelectedValue != "0")
					{
						sqlQuery.Append(" and h.`Dept`=@dept");
					}
					if (ddlPdept.SelectedValue != "0")
					{
						sqlQuery.Append(" AND sd.`ParentID`=@PDID ");
					}
				}
				else
				{
					sqlQuery.Append(" and h.Emp_No=@Emp_No");
				}
				//		sqlQuery.Append(@" UNION ALL SELECT h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'Domestic Delivery' AS  Description , hc.DomesticDelivery AS Amount FROM hr_commissionprocess hc 
				//INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=hc.Year AND h.SalaryMonth=hc.Month AND h.Emp_No=hc.emp_no
				//INNER JOIN hr_subdepartment sd ON sd.`SDID`=h.`Dept`
				//INNER JOIN hr_employeepersonaldetail p ON p.`EMP_NO`=h.`Emp_No`
				//WHERE h.SalaryYear =@year AND h.SalaryMonth = @month");
				//		if (dept.Checked)
				//		{
				//			if (ddlCity.SelectedValue != "00" && !string.IsNullOrEmpty(ddlCity.SelectedValue))
				//			{
				//				sqlQuery.Append(" AND p.`P_CITY_CODE`=@cityID ");
				//			}
				//			if (ddlDepartments.SelectedValue != "0")
				//			{
				//				sqlQuery.Append(" and h.`Dept`=@dept");
				//			}
				//			if (ddlPdept.SelectedValue != "0")
				//			{
				//				sqlQuery.Append(" AND sd.`ParentID`=@PDID ");
				//			}
				//		}
				//		else
				//		{
				//			sqlQuery.Append(" and h.Emp_No=@Emp_No");
				//		}
				sqlQuery.Append(@" UNION ALL SELECT h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'International Credit' AS  Description , hc.INTL_CREDIT AS Amount FROM hr_commissionprocess hc 
 INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=hc.Year AND h.SalaryMonth=hc.Month AND h.Emp_No=hc.emp_no
 INNER JOIN hr_subdepartment sd ON sd.`SDID`=h.`Dept`
 INNER JOIN hr_employeepersonaldetail p ON p.`EMP_NO`=h.`Emp_No`
 WHERE h.SalaryYear =@year AND h.SalaryMonth = @month");
				if (dept.Checked)
				{
					if (ddlCity.SelectedValue != "00" && !string.IsNullOrEmpty(ddlCity.SelectedValue))
					{
						sqlQuery.Append(" AND p.`P_CITY_CODE`=@cityID ");
					}
					if (ddlDepartments.SelectedValue != "0")
					{
						sqlQuery.Append(" and h.`Dept`=@dept");
					}
					if (ddlPdept.SelectedValue != "0")
					{
						sqlQuery.Append(" AND sd.`ParentID`=@PDID ");
					}
				}
				else
				{
					sqlQuery.Append(" and h.Emp_No=@Emp_No");
				}
				/* sqlQuery.Append(@" UNION ALL SELECT h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'Porter' AS  Description , hc.Porter AS Amount FROM hr_commissionprocess hc 
	  INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=hc.Year AND h.SalaryMonth=hc.Month AND h.Emp_No=hc.emp_no
	  WHERE h.SalaryYear =@year AND h.SalaryMonth = @month");
				 if (dept.Checked)
				 {
					 sqlQuery.Append(" and h.dept=@dept");
				 }
				 else
				 {
					 sqlQuery.Append(" and h.Emp_No=@Emp_No");
				 }*/
				sqlQuery.Append(@" UNION ALL SELECT h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'E-Commerce Delivery Incentive' AS  Description , hc.COD AS Amount FROM hr_commissionprocess hc 
 INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=hc.Year AND h.SalaryMonth=hc.Month AND h.Emp_No=hc.emp_no
 INNER JOIN hr_subdepartment sd ON sd.`SDID`=h.`Dept`
 INNER JOIN hr_employeepersonaldetail p ON p.`EMP_NO`=h.`Emp_No`
 WHERE h.SalaryYear =@year AND h.SalaryMonth = @month");



				if (dept.Checked)
				{
					if (ddlCity.SelectedValue != "00" && !string.IsNullOrEmpty(ddlCity.SelectedValue))
					{
						sqlQuery.Append(" AND p.`P_CITY_CODE`=@cityID ");
					}
					if (ddlDepartments.SelectedValue != "0")
					{
						sqlQuery.Append(" and h.`Dept`=@dept");
					}
					if (ddlPdept.SelectedValue != "0")
					{
						sqlQuery.Append(" AND sd.`ParentID`=@PDID ");
					}
				}
				else
				{
					sqlQuery.Append(" and h.Emp_No=@Emp_No");
				}
				//           sqlQuery.Append(@" UNION ALL SELECT h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'Overnight' AS  Description , hc.OVERNIGHT AS Amount FROM hr_commissionprocess hc 
				//INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=hc.Year AND h.SalaryMonth=hc.Month AND h.Emp_No=hc.emp_no
				//INNER JOIN hr_subdepartment sd ON sd.`SDID` = h.`Dept`
				//INNER JOIN hr_employeepersonaldetail p ON p.`EMP_NO`=h.`Emp_No`
				//WHERE h.SalaryYear =@year AND h.SalaryMonth = @month");
				//           if (dept.Checked)
				//           {
				//               if (ddlCity.SelectedValue != "00" && !string.IsNullOrEmpty(ddlCity.SelectedValue))
				//               {
				//                   sqlQuery.Append(" AND p.`P_CITY_CODE`=@cityID ");
				//               }
				//               if (ddlDepartments.SelectedValue != "0")
				//               {
				//                   sqlQuery.Append(" and h.`Dept`=@dept");
				//               }
				//               if (ddlPdept.SelectedValue != "0")
				//               {
				//                   sqlQuery.Append(" AND sd.`ParentID`=@PDID ");
				//               }
				//           }
				//           else
				//           {
				//               sqlQuery.Append(" and h.Emp_No=@Emp_No");
				//           }
				//            sqlQuery.Append(@" UNION ALL SELECT h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'Leopards Box' AS  Description , hc.YB1KG + hc.YB2KG + hc.YB5KG + hc.YB10KG + hc.YB15KG + hc.YB25KG AS Amount FROM hr_commissionprocess hc 
				// INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=hc.Year AND h.SalaryMonth=hc.Month AND h.Emp_No=hc.emp_no
				//INNER JOIN hr_subdepartment sd ON sd.sdid =  h.dept
				// INNER JOIN hr_employeepersonaldetail p ON p.`EMP_NO`=h.`Emp_No`
				// WHERE h.SalaryYear =@year AND h.SalaryMonth = @month");
				//            if (dept.Checked)
				//            {
				//                if (ddlCity.SelectedValue != "00" && !string.IsNullOrEmpty(ddlCity.SelectedValue))
				//                {
				//                    sqlQuery.Append(" AND p.`P_CITY_CODE`=@cityID ");
				//                }
				//                if (ddlDepartments.SelectedValue != "0")
				//                {
				//                    sqlQuery.Append(" and h.`Dept`=@dept");
				//                }
				//                if (ddlPdept.SelectedValue != "0")
				//                {
				//                    sqlQuery.Append(" AND sd.`ParentID`=@PDID ");
				//                }
				//            }
				//            else
				//            {
				//                sqlQuery.Append(" and h.Emp_No=@Emp_No");
				//            }
				//           sqlQuery.Append(@" UNION ALL SELECT h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'Flayer' AS  Description , hc.FLAYER AS Amount FROM hr_commissionprocess hc 
				//INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=hc.Year AND h.SalaryMonth=hc.Month AND h.Emp_No=hc.emp_no
				//INNER JOIN hr_subdepartment sd ON sd.`SDID`=h.`Dept`
				//INNER JOIN hr_employeepersonaldetail p ON p.`EMP_NO`= h.`Emp_No`
				//WHERE h.SalaryYear =@year AND h.SalaryMonth = @month");
				//           if (dept.Checked)
				//           {
				//               if (ddlCity.SelectedValue != "00" && !string.IsNullOrEmpty(ddlCity.SelectedValue))
				//               {
				//                   sqlQuery.Append(" AND p.`P_CITY_CODE`=@cityID ");
				//               }
				//               if (ddlDepartments.SelectedValue != "0")
				//               {
				//                   sqlQuery.Append(" and h.`Dept`=@dept");
				//               }
				//               if (ddlPdept.SelectedValue != "0")
				//               {
				//                   sqlQuery.Append(" AND sd.`ParentID`=@PDID ");
				//               }
				//           }
				//           else
				//           {
				//               sqlQuery.Append(" and h.Emp_No=@Emp_No");
				//           }
				//            sqlQuery.Append(@" UNION ALL SELECT h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'Economy' AS  Description , hc.DETAIN AS Amount FROM hr_commissionprocess hc 
				// INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=hc.Year AND h.SalaryMonth=hc.Month AND h.Emp_No=hc.emp_no
				// INNER JOIN hr_subdepartment sd ON sd.`SDID`=h.`Dept`
				//INNER JOIN hr_employeepersonaldetail p ON p.`EMP_NO`=h.`Emp_No`
				// WHERE h.SalaryYear =@year AND h.SalaryMonth = @month");
				//            if (dept.Checked)
				//            {
				//                if (ddlCity.SelectedValue != "00" && !string.IsNullOrEmpty(ddlCity.SelectedValue))
				//                {
				//                    sqlQuery.Append(" AND p.`P_CITY_CODE`=@cityID ");
				//                }
				//                if (ddlDepartments.SelectedValue != "0")
				//                {
				//                    sqlQuery.Append(" and h.`Dept`=@dept");
				//                }
				//                if (ddlPdept.SelectedValue != "0")
				//                {
				//                    sqlQuery.Append(" AND sd.`ParentID`=@PDID ");
				//                }
				//            }
				//            else
				//            {
				//                sqlQuery.Append(" and h.Emp_No=@Emp_No");
				//            }
				//           sqlQuery.Append(@" UNION ALL SELECT h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'Overland Cash Booking' AS  Description , hc.OVERLAND AS Amount FROM hr_commissionprocess hc 
				//INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=hc.Year AND h.SalaryMonth=hc.Month AND h.Emp_No=hc.emp_no
				//INNER JOIN hr_subdepartment sd ON sd.`SDID`=h.`Dept`
				//INNER JOIN hr_employeepersonaldetail p ON p.`EMP_NO`=h.`Emp_No`
				//WHERE h.SalaryYear =@year AND h.SalaryMonth = @month");
				//           if (dept.Checked)
				//           {
				//               if (ddlCity.SelectedValue != "00" && !string.IsNullOrEmpty(ddlCity.SelectedValue))
				//               {
				//                   sqlQuery.Append(" AND p.`P_CITY_CODE`=@cityID ");
				//               }
				//               if (ddlDepartments.SelectedValue != "0")
				//               {
				//                   sqlQuery.Append(" and h.`Dept`=@dept");
				//               }
				//               if (ddlPdept.SelectedValue != "0")
				//               {
				//                   sqlQuery.Append(" AND sd.`ParentID`=@PDID ");
				//               }
				//           }
				//           else
				//           {
				//               sqlQuery.Append(" and h.Emp_No=@Emp_No");
				//           }

				sqlQuery.Append(@" UNION ALL SELECT h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'Prepaid' AS  Description , hc.PREPAID AS Amount FROM hr_commissionprocess hc 
 INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=hc.Year AND h.SalaryMonth=hc.Month AND h.Emp_No=hc.emp_no
 INNER JOIN hr_subdepartment sd ON sd.`SDID`=h.`Dept`
 INNER JOIN hr_employeepersonaldetail p ON p.`EMP_NO`=h.`Emp_No`
 WHERE h.SalaryYear =@year AND h.SalaryMonth = @month");
				if (dept.Checked)
				{
					if (ddlCity.SelectedValue != "00" && !string.IsNullOrEmpty(ddlCity.SelectedValue))
					{
						sqlQuery.Append(" AND p.`P_CITY_CODE`=@cityID ");
					}
					if (ddlDepartments.SelectedValue != "0")
					{
						sqlQuery.Append(" and h.`Dept`=@dept");
					}
					if (ddlPdept.SelectedValue != "0")
					{
						sqlQuery.Append(" AND sd.`ParentID`=@PDID ");
					}
				}
				else
				{
					sqlQuery.Append(" and h.Emp_No=@Emp_No");
				}

				//           sqlQuery.Append(@" UNION ALL SELECT h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'Giftwift' AS  Description , hc.LOVELINE AS Amount FROM hr_commissionprocess hc 
				//INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=hc.Year AND h.SalaryMonth=hc.Month AND h.Emp_No=hc.emp_no
				//INNER JOIN hr_subdepartment sd ON sd.`SDID`= h.`Dept`
				//INNER JOIN hr_employeepersonaldetail p ON p.`EMP_NO` =  h.`Emp_No`
				//WHERE h.SalaryYear =@year AND h.SalaryMonth = @month");
				//           if (dept.Checked)
				//           {
				//              if (ddlCity.SelectedValue != "00" && !string.IsNullOrEmpty(ddlCity.SelectedValue))
				//               {
				//                   sqlQuery.Append(" AND p.`P_CITY_CODE`=@cityID ");
				//               }
				//               if (ddlDepartments.SelectedValue != "0")
				//               {
				//                   sqlQuery.Append(" and h.`Dept`=@dept");
				//               }
				//               if (ddlPdept.SelectedValue != "0")
				//               {
				//                   sqlQuery.Append(" AND sd.`ParentID`=@PDID ");
				//               }
				//           }
				//           else
				//           {
				//               sqlQuery.Append(" and h.Emp_No=@Emp_No");
				//           }
				sqlQuery.Append(@" UNION ALL SELECT h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'International Cash' AS  Description , hc.INTL_CASH AS Amount FROM hr_commissionprocess hc 
 INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=hc.Year AND h.SalaryMonth=hc.Month AND h.Emp_No=hc.emp_no
 INNER JOIN hr_subdepartment sd ON sd.`SDID` = h.`Dept`
 INNER JOIN hr_employeepersonaldetail p ON p.`EMP_NO` = h.`Emp_No`
 WHERE h.SalaryYear =@year AND h.SalaryMonth = @month");
				if (dept.Checked)
				{
					if (ddlCity.SelectedValue != "00" && !string.IsNullOrEmpty(ddlCity.SelectedValue))
					{
						sqlQuery.Append(" AND p.`P_CITY_CODE`=@cityID ");
					}
					if (ddlDepartments.SelectedValue != "0")
					{
						sqlQuery.Append(" and h.`Dept`=@dept");
					}
					if (ddlPdept.SelectedValue != "0")
					{
						sqlQuery.Append(" AND sd.`ParentID`=@PDID ");
					}
				}
				else
				{
					sqlQuery.Append(" and h.Emp_No=@Emp_No");
				}

				sqlQuery.Append(@" UNION ALL SELECT h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'Overland Credit Booking' AS  Description , hc.OLE_Credit_Booking AS Amount FROM hr_commissionprocess hc 
 INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=hc.Year AND h.SalaryMonth=hc.Month AND h.Emp_No=hc.emp_no
 INNER JOIN hr_subdepartment sd ON sd.`SDID` = h.`Dept`
 INNER JOIN hr_employeepersonaldetail p ON p.`EMP_NO` = h.`Emp_No`
 WHERE h.SalaryYear =@year AND h.SalaryMonth = @month");
				if (dept.Checked)
				{
					if (ddlCity.SelectedValue != "00" && !string.IsNullOrEmpty(ddlCity.SelectedValue))
					{
						sqlQuery.Append(" AND p.`P_CITY_CODE`=@cityID ");
					}
					if (ddlDepartments.SelectedValue != "0")
					{
						sqlQuery.Append(" and h.`Dept`=@dept");
					}
					if (ddlPdept.SelectedValue != "0")
					{
						sqlQuery.Append(" AND sd.`ParentID`=@PDID ");
					}
				}
				else
				{
					sqlQuery.Append(" and h.Emp_No=@Emp_No");
				}

				sqlQuery.Append(@" UNION ALL SELECT h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'OLE Shipment Processing Incentive' AS  Description , (hc.OLE_Dispatch_Proper + hc.OLE_Transit_Dispatch + hc.OLE_Delivery_OPS) AS Amount FROM hr_commissionprocess hc 
 INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=hc.Year AND h.SalaryMonth=hc.Month AND h.Emp_No=hc.emp_no
 INNER JOIN hr_subdepartment sd ON sd.`SDID` = h.`Dept`
INNER JOIN hr_employeepersonaldetail p ON p.`EMP_NO` = h.`Emp_No`
 WHERE h.SalaryYear =@year AND h.SalaryMonth = @month");
				if (dept.Checked)
				{
					if (ddlCity.SelectedValue != "00" && !string.IsNullOrEmpty(ddlCity.SelectedValue))
					{
						sqlQuery.Append(" AND p.`P_CITY_CODE`=@cityID ");
					}
					if (ddlDepartments.SelectedValue != "0")
					{
						sqlQuery.Append(" and h.`Dept`=@dept");
					}
					if (ddlPdept.SelectedValue != "0")
					{
						sqlQuery.Append(" AND sd.`ParentID`=@PDID ");
					}
				}
				else
				{
					sqlQuery.Append(" and h.Emp_No=@Emp_No");
				}

				//			sqlQuery.Append(@" UNION ALL SELECT h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'Overland Transit Dispatch' AS  Description , hc.OLE_Transit_Dispatch AS Amount FROM hr_commissionprocess hc 
				// INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=hc.Year AND h.SalaryMonth=hc.Month AND h.Emp_No=hc.emp_no
				// INNER JOIN hr_subdepartment sd ON sd.`SDID` = h.`Dept`
				//INNER JOIN hr_employeepersonaldetail p ON p.`EMP_NO` = h.`Emp_No`
				// WHERE h.SalaryYear =@year AND h.SalaryMonth = @month");
				//			if (dept.Checked)
				//			{
				//				if (ddlCity.SelectedValue != "00" && !string.IsNullOrEmpty(ddlCity.SelectedValue))
				//				{
				//					sqlQuery.Append(" AND p.`P_CITY_CODE`=@cityID ");
				//				}
				//				if (ddlDepartments.SelectedValue != "0")
				//				{
				//					sqlQuery.Append(" and h.`Dept`=@dept");
				//				}
				//				if (ddlPdept.SelectedValue != "0")
				//				{
				//					sqlQuery.Append(" AND sd.`ParentID`=@PDID ");
				//				}
				//			}
				//			else
				//			{
				//				sqlQuery.Append(" and h.Emp_No=@Emp_No");
				//			}

				//		sqlQuery.Append(@" UNION ALL SELECT h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'Overland Dest Arrival' AS  Description , hc.OLE_Delivery_OPS AS Amount FROM hr_commissionprocess hc 
				//INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=hc.Year AND h.SalaryMonth=hc.Month AND h.Emp_No=hc.emp_no
				//INNER JOIN hr_subdepartment sd  ON sd.`SDID` = h.`Dept`
				//INNER JOIN hr_employeepersonaldetail p ON p.`EMP_NO`= h.`Emp_No`
				//WHERE h.SalaryYear =@year AND h.SalaryMonth = @month");
				//		if (dept.Checked)
				//		{
				//			if (ddlCity.SelectedValue != "00" && !string.IsNullOrEmpty(ddlCity.SelectedValue))
				//			{
				//				sqlQuery.Append(" AND p.`P_CITY_CODE`=@cityID ");
				//			}
				//			if (ddlDepartments.SelectedValue != "0")
				//			{
				//				sqlQuery.Append(" and h.`Dept`=@dept");
				//			}
				//			if (ddlPdept.SelectedValue != "0")
				//			{
				//				sqlQuery.Append(" AND sd.`ParentID`=@PDID ");
				//			}
				//		}
				//		else
				//		{
				//			sqlQuery.Append(" and h.Emp_No=@Emp_No");
				//		}

				//           sqlQuery.Append(@" UNION ALL SELECT h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'Overland Delivery' AS  Description , hc.OLE_Delivery AS Amount FROM hr_commissionprocess hc 
				//INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=hc.Year AND h.SalaryMonth=hc.Month AND h.Emp_No=hc.emp_no
				//INNER JOIN hr_subdepartment sd ON sd.`SDID` = h.`Dept`
				//INNER JOIN hr_employeepersonaldetail p ON p.`EMP_NO` = h.`Emp_No`
				//WHERE h.SalaryYear =@year AND h.SalaryMonth = @month");
				//           if (dept.Checked)
				//           {
				//               if (ddlCity.SelectedValue != "00" && !string.IsNullOrEmpty(ddlCity.SelectedValue))
				//               {
				//                   sqlQuery.Append(" AND p.`P_CITY_CODE`=@cityID ");
				//               }
				//               if (ddlDepartments.SelectedValue != "0")
				//               {
				//                   sqlQuery.Append(" and h.`Dept`=@dept");
				//               }
				//               if (ddlPdept.SelectedValue != "0")
				//               {
				//                   sqlQuery.Append(" AND sd.`ParentID`=@PDID ");
				//               }
				//           }
				//           else
				//           {
				//               sqlQuery.Append(" and h.Emp_No=@Emp_No");
				//           }

				//           sqlQuery.Append(@" UNION ALL 
				//SELECT  h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'MOFA_OTO' AS  Description , hc.`MOFA_OTO` AS Amount
				//FROM hr_commissionprocess hc 
				//INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=hc.Year AND h.SalaryMonth=hc.Month AND h.Emp_No=hc.emp_no
				//INNER JOIN hr_subdepartment sd ON sd.`SDID` = h.`Dept`
				//INNER JOIN hr_employeepersonaldetail p ON p.`EMP_NO` = h.`Emp_No`
				//WHERE h.SalaryYear =@year AND h.SalaryMonth = @month");
				//           if (dept.Checked)
				//           {
				//               if (ddlCity.SelectedValue != "00" && !string.IsNullOrEmpty(ddlCity.SelectedValue))
				//               {
				//                   sqlQuery.Append(" AND p.`P_CITY_CODE`=@cityID ");
				//               }
				//               if (ddlDepartments.SelectedValue != "0")
				//               {
				//                   sqlQuery.Append(" and h.`Dept`=@dept");
				//               }
				//               if (ddlPdept.SelectedValue != "0")
				//               {
				//                   sqlQuery.Append(" AND sd.`ParentID`=@PDID ");
				//               }
				//           }
				//           else
				//           {
				//               sqlQuery.Append(" and h.Emp_No=@Emp_No");
				//           }

				//           sqlQuery.Append(@" UNION ALL
				//SELECT  h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'MOFA_OTD' AS  Description , hc.`MOFA_OTD` AS Amount
				//FROM hr_commissionprocess hc 
				//INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=hc.Year AND h.SalaryMonth=hc.Month AND h.Emp_No=hc.emp_no
				//INNER JOIN hr_subdepartment sd ON sd.`SDID` = h.`Dept`
				//INNER JOIN hr_employeepersonaldetail p ON p.`EMP_NO` = h.`Emp_No`
				//WHERE h.SalaryYear =@year AND h.SalaryMonth = @month
				//");

				//           if (dept.Checked)
				//           {
				//               if (ddlCity.SelectedValue != "00" && !string.IsNullOrEmpty(ddlCity.SelectedValue))
				//               {
				//                   sqlQuery.Append(" AND p.`P_CITY_CODE`=@cityID ");
				//               }
				//               if (ddlDepartments.SelectedValue != "0")
				//               {
				//                   sqlQuery.Append(" and h.`Dept`=@dept");
				//               }
				//               if (ddlPdept.SelectedValue != "0")
				//               {
				//                   sqlQuery.Append(" AND sd.`ParentID`=@PDID ");
				//               }
				//           }
				//           else
				//           {
				//               sqlQuery.Append(" and h.Emp_No=@Emp_No");
				//           }


				sqlQuery.Append(@" UNION ALL
 SELECT  h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'RMS_Cod_Booking' AS  Description , hc.`Rms_Cod_Booking` AS Amount
 FROM hr_commissionprocess hc 
 INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=hc.Year AND h.SalaryMonth=hc.Month AND h.Emp_No=hc.emp_no
 INNER JOIN hr_subdepartment sd ON sd.`SDID` = h.`Dept`
 INNER JOIN hr_employeepersonaldetail p ON p.`EMP_NO` = h.`Emp_No`
 WHERE h.SalaryYear =@year AND h.SalaryMonth = @month
 ");
				if (dept.Checked)
				{
					if (ddlCity.SelectedValue != "00" && !string.IsNullOrEmpty(ddlCity.SelectedValue))
					{
						sqlQuery.Append(" AND p.`P_CITY_CODE`=@cityID ");
					}
					if (ddlDepartments.SelectedValue != "0")
					{
						sqlQuery.Append(" and h.`Dept`=@dept");
					}
					if (ddlPdept.SelectedValue != "0")
					{
						sqlQuery.Append(" AND sd.`ParentID`=@PDID ");
					}
				}
				else
				{
					sqlQuery.Append(" and h.Emp_No=@Emp_No");
				}

				//            sqlQuery.Append(@" UNION ALL
				// SELECT  h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'RBI Incentive' AS  Description , 
				//(hc.`CEB_UpTo_2Kg`+hc.`CEB_Above_2Kg`+hc.`Cor_Economy_Booking`+hc.`Cor_Ole_Booking`+hc.`CASH_EXP_BKG_UpTo_2Kg`+hc.`CASH_EXP_BKG_Above_2Kg`+
				//hc.`CASH_Leop_BOX_Above_2Kg`  + hc.`CASH_Economy_Booking` + hc.`CASH_OLE_Booking`) AS Amount
				// FROM hr_commissionprocess hc 
				// INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=hc.Year AND h.SalaryMonth=hc.Month AND h.Emp_No=hc.emp_no
				// INNER JOIN hr_subdepartment sd ON sd.`SDID` = h.`Dept`
				// INNER JOIN hr_employeepersonaldetail p ON p.`EMP_NO` = h.`Emp_No`
				// WHERE h.SalaryYear =@year AND h.SalaryMonth = @month
				// ");

				sqlQuery.Append(@" UNION ALL
 SELECT  h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'RBI Pickup Incentive' AS  Description , 
(hc.`CEB_Upto_2KG_Exis`+hc.`CEB_Upto_2KG_New`+hc.`CEB_Above_2Kg_Exis`+hc.`CEB_Above_2Kg_New`+hc.`ECON_Credit_Booking_Exis`+hc.`ECON_Credit_Booking_New`+
hc.`OLE_CORP_Booking_Exis`  + hc.`OLE_CORP_Booking_New` ) AS Amount
 FROM hr_commissionprocess hc 
 INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=hc.Year AND h.SalaryMonth=hc.Month AND h.Emp_No=hc.emp_no
 INNER JOIN hr_subdepartment sd ON sd.`SDID` = h.`Dept`
 INNER JOIN hr_employeepersonaldetail p ON p.`EMP_NO` = h.`Emp_No`
  -- LEFT JOIN lcs_hr.hr_empcommadjdtl adj ON p.`EMP_NO`=adj.Emp_No AND adj.Year =@year AND adj.Month = @month  AND adj.Adjusment_Type_id IN (1)
 WHERE h.SalaryYear =@year AND h.SalaryMonth = @month
 ");

				if (dept.Checked)
				{
					if (ddlCity.SelectedValue != "00" && !string.IsNullOrEmpty(ddlCity.SelectedValue))
					{
						sqlQuery.Append(" AND p.`P_CITY_CODE`=@cityID ");
					}
					if (ddlDepartments.SelectedValue != "0")
					{
						sqlQuery.Append(" and h.`Dept`=@dept");
					}
					if (ddlPdept.SelectedValue != "0")
					{
						sqlQuery.Append(" AND sd.`ParentID`=@PDID ");
					}
				}
				else
				{
					sqlQuery.Append(" and h.Emp_No=@Emp_No");
				}


				// insurance Com
				//            sqlQuery.Append(@" UNION ALL
				//  SELECT  h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'Insurance Comission' AS  Description , 
				//(hc.Insurance_Com) AS Amount
				// FROM hr_commissionprocess hc 
				// INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=hc.Year AND h.SalaryMonth=hc.Month AND h.Emp_No=hc.emp_no
				// INNER JOIN hr_subdepartment sd ON sd.`SDID` = h.`Dept`
				// INNER JOIN hr_employeepersonaldetail p ON p.`EMP_NO` = h.`Emp_No`
				// WHERE h.SalaryYear =@year AND h.SalaryMonth = @month
				// ");

				//            if (dept.Checked)
				//            {
				//                if (ddlCity.SelectedValue != "00" && !string.IsNullOrEmpty(ddlCity.SelectedValue))
				//                {
				//                    sqlQuery.Append(" AND p.`P_CITY_CODE`=@cityID ");
				//                }
				//                if (ddlDepartments.SelectedValue != "0")
				//                {
				//                    sqlQuery.Append(" and h.`Dept`=@dept");
				//                }
				//                if (ddlPdept.SelectedValue != "0")
				//                {
				//                    sqlQuery.Append(" AND sd.`ParentID`=@PDID ");
				//                }
				//            }
				//            else
				//            {
				//                sqlQuery.Append(" and h.Emp_No=@Emp_No");
				//            }



				sqlQuery.Append(@" UNION ALL SELECT h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'Minimum Incentive Adjustment' AS  Description , IFNULL(adj.Amount,0) AS Amount 
FROM hr_commissionprocess hc 
 INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=hc.Year AND h.SalaryMonth=hc.Month AND h.Emp_No=hc.emp_no
 INNER JOIN hr_subdepartment sd ON sd.`SDID`= h.`Dept`
 INNER JOIN hr_employeepersonaldetail p ON p.`EMP_NO` = h.`Emp_No`
 LEFT JOIN `hr_empcommadjdtl` adj ON adj.`Emp_No` = hc.`emp_no` AND adj.`Month` = @month AND adj.year = @year  AND adj.Adjusment_Type_id = 0
 WHERE h.SalaryYear =@year AND h.SalaryMonth = @month ");
				if (dept.Checked)
				{
					if (ddlCity.SelectedValue != "00" && !string.IsNullOrEmpty(ddlCity.SelectedValue))
					{
						sqlQuery.Append(" AND p.`P_CITY_CODE`=@cityID ");
					}
					if (ddlDepartments.SelectedValue != "0")
					{
						sqlQuery.Append(" and h.`Dept`=@dept");
					}
					if (ddlPdept.SelectedValue != "0")
					{
						sqlQuery.Append(" AND sd.`ParentID`=@PDID ");
					}
				}
				else
				{
					sqlQuery.Append(" AND h.Emp_No= @Emp_No");
				}

				// Express
				sqlQuery.Append(@" UNION ALL
  SELECT  h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'Express Comission' AS  Description , 
(hc.`YB1KG`+hc.`YB2KG`+hc.`YB5KG`+hc.`YB10KG`+hc.`YB15KG`+hc.`YB25KG`+
hc.`FLAYER`+hc.`DETAIN`+hc.`OVERLAND`+hc.`PREPAID`+hc.`LOVELINE`+hc.`INTL_CASH`+
hc.`AllInOne`+hc.`DocumnetCare`+hc.`MTD`+hc.`VAS`+hc.`IntlDox`+hc.`IntlEconomy`+
hc.`IntlParcel`  + hc.`ONUpto1kg`
+ hc.`ONAbove1kg` 
+ hc.`ONUpto1kgRetailCOD` 
+ hc.`ONAbove1kgRetailCOD` + hc.`EconomyRetail` + hc.`YB1KGRetail` + hc.`YB2KGRetail` 
+ hc.`YB5KGRetail` 
+ hc.`YB10KGRetail` + hc.`YB15KGRetail` + hc.`YB25KGRetail`  + hc.`MyCollect` + hc.`Attestation` + hc.`Insurance_Com` ) AS Amount
 FROM hr_commissionprocess hc 
 INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=hc.Year AND h.SalaryMonth=hc.Month AND h.Emp_No=hc.emp_no
 INNER JOIN hr_subdepartment sd ON sd.`SDID` = h.`Dept`
 INNER JOIN hr_employeepersonaldetail p ON p.`EMP_NO` = h.`Emp_No`
 -- LEFT JOIN lcs_hr.hr_empcommadjdtl adj ON p.`EMP_NO`=adj.Emp_No AND adj.Year = @year AND adj.Month = @month 
 WHERE h.SalaryYear =@year AND h.SalaryMonth = @month
 ");

				if (dept.Checked)
				{
					if (ddlCity.SelectedValue != "00" && !string.IsNullOrEmpty(ddlCity.SelectedValue))
					{
						sqlQuery.Append(" AND p.`P_CITY_CODE`=@cityID ");
					}
					if (ddlDepartments.SelectedValue != "0")
					{
						sqlQuery.Append(" and h.`Dept`=@dept");
					}
					if (ddlPdept.SelectedValue != "0")
					{
						sqlQuery.Append(" AND sd.`ParentID`=@PDID ");
					}
				}
				else
				{
					sqlQuery.Append(" and h.Emp_No=@Emp_No");
				}

				// Project
				sqlQuery.Append(@" UNION ALL
  SELECT  h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'Project Comission' AS  Description , 
(hc.`Project_Local_Exis`+hc.`Project_Local_New`+hc.`Project_Domestic_Exis`+hc.`Project_Domestic_New`) AS Amount
 FROM hr_commissionprocess hc 
 INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=hc.Year AND h.SalaryMonth=hc.Month AND h.Emp_No=hc.emp_no
 INNER JOIN hr_subdepartment sd ON sd.`SDID` = h.`Dept`
 INNER JOIN hr_employeepersonaldetail p ON p.`EMP_NO` = h.`Emp_No`
 WHERE h.SalaryYear =@year AND h.SalaryMonth = @month
 ");

				if (dept.Checked)
				{
					if (ddlCity.SelectedValue != "00" && !string.IsNullOrEmpty(ddlCity.SelectedValue))
					{
						sqlQuery.Append(" AND p.`P_CITY_CODE`=@cityID ");
					}
					if (ddlDepartments.SelectedValue != "0")
					{
						sqlQuery.Append(" and h.`Dept`=@dept");
					}
					if (ddlPdept.SelectedValue != "0")
					{
						sqlQuery.Append(" AND sd.`ParentID`=@PDID ");
					}
				}
				else
				{
					sqlQuery.Append(" and h.Emp_No=@Emp_No");
				}

				// VAS 
				sqlQuery.Append(@" UNION ALL
  SELECT  h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'VAS / Special Delivery Incentive' AS  Description , 
(hc.`Credit_Debit_Card`+hc.`ECommerce_Zero_COD`+hc.`Passport`+hc.`CNIC_Card` ) AS Amount
 FROM hr_commissionprocess hc 
 INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=hc.Year AND h.SalaryMonth=hc.Month AND h.Emp_No=hc.emp_no
 INNER JOIN hr_subdepartment sd ON sd.`SDID` = h.`Dept`
 INNER JOIN hr_employeepersonaldetail p ON p.`EMP_NO` = h.`Emp_No`
 WHERE h.SalaryYear =@year AND h.SalaryMonth = @month
 ");

				if (dept.Checked)
				{
					if (ddlCity.SelectedValue != "00" && !string.IsNullOrEmpty(ddlCity.SelectedValue))
					{
						sqlQuery.Append(" AND p.`P_CITY_CODE`=@cityID ");
					}
					if (ddlDepartments.SelectedValue != "0")
					{
						sqlQuery.Append(" and h.`Dept`=@dept");
					}
					if (ddlPdept.SelectedValue != "0")
					{
						sqlQuery.Append(" AND sd.`ParentID`=@PDID ");
					}
				}
				else
				{
					sqlQuery.Append(" and h.Emp_No=@Emp_No");
				}

				// Return COD
				sqlQuery.Append(@" UNION ALL
  SELECT  h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'ECom Return Shipment Delivery Incentive' AS  Description , 
(hc.`Return_E_Com` ) AS Amount
 FROM hr_commissionprocess hc 
 INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=hc.Year AND h.SalaryMonth=hc.Month AND h.Emp_No=hc.emp_no
 INNER JOIN hr_subdepartment sd ON sd.`SDID` = h.`Dept`
 INNER JOIN hr_employeepersonaldetail p ON p.`EMP_NO` = h.`Emp_No`
 WHERE h.SalaryYear =@year AND h.SalaryMonth = @month
 ");

				if (dept.Checked)
				{
					if (ddlCity.SelectedValue != "00" && !string.IsNullOrEmpty(ddlCity.SelectedValue))
					{
						sqlQuery.Append(" AND p.`P_CITY_CODE`=@cityID ");
					}
					if (ddlDepartments.SelectedValue != "0")
					{
						sqlQuery.Append(" and h.`Dept`=@dept");
					}
					if (ddlPdept.SelectedValue != "0")
					{
						sqlQuery.Append(" AND sd.`ParentID`=@PDID ");
					}
				}
				else
				{
					sqlQuery.Append(" and h.Emp_No=@Emp_No");
				}


				// COD Pickup
				sqlQuery.Append(@" UNION ALL
  SELECT  h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'ECommerce Pickup Incentive' AS  Description , 
(hc.`Pickup_Leopard` ) AS Amount
 FROM hr_commissionprocess hc 
 INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=hc.Year AND h.SalaryMonth=hc.Month AND h.Emp_No=hc.emp_no
 INNER JOIN hr_subdepartment sd ON sd.`SDID` = h.`Dept`
 INNER JOIN hr_employeepersonaldetail p ON p.`EMP_NO` = h.`Emp_No`
 WHERE h.SalaryYear =@year AND h.SalaryMonth = @month
 ");

				if (dept.Checked)
				{
					if (ddlCity.SelectedValue != "00" && !string.IsNullOrEmpty(ddlCity.SelectedValue))
					{
						sqlQuery.Append(" AND p.`P_CITY_CODE`=@cityID ");
					}
					if (ddlDepartments.SelectedValue != "0")
					{
						sqlQuery.Append(" and h.`Dept`=@dept");
					}
					if (ddlPdept.SelectedValue != "0")
					{
						sqlQuery.Append(" AND sd.`ParentID`=@PDID ");
					}
				}
				else
				{
					sqlQuery.Append(" and h.Emp_No=@Emp_No");
				}

				sqlQuery.Append(@" UNION ALL SELECT h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'ECommerce Shipment - 1st Attempt Bonus' AS  Description , hc.Cod_Bonus AS Amount FROM hr_commissionprocess hc 
 INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=hc.Year AND h.SalaryMonth=hc.Month AND h.Emp_No=hc.emp_no
 INNER JOIN hr_subdepartment sd ON sd.`SDID` = h.`Dept`
 INNER JOIN hr_employeepersonaldetail p ON p.`EMP_NO` = h.`Emp_No`
 WHERE h.SalaryYear =@year AND h.SalaryMonth = @month ");
				if (dept.Checked)
				{
					if (ddlCity.SelectedValue != "00" && !string.IsNullOrEmpty(ddlCity.SelectedValue))
					{
						sqlQuery.Append(" AND p.`P_CITY_CODE`=@cityID ");
					}
					if (ddlDepartments.SelectedValue != "0")
					{
						sqlQuery.Append(" and h.`Dept`=@dept");
					}
					if (ddlPdept.SelectedValue != "0")
					{
						sqlQuery.Append(" AND sd.`ParentID`=@PDID ");
					}
				}
				else
				{
					sqlQuery.Append(" and h.Emp_No=@Emp_No");
				}



				//OLE
				sqlQuery.Append(@" UNION ALL SELECT h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'Overland Delivery Incentive' AS  Description , ole.ole_delivery AS Amount FROM hr_commissionprocess ole 
 INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=ole.Year AND h.SalaryMonth=ole.Month AND h.Emp_No=ole.emp_no
 INNER JOIN hr_subdepartment sd ON sd.`SDID`=h.`Dept`
 INNER JOIN hr_employeepersonaldetail p ON p.`EMP_NO`=h.`Emp_No`
 WHERE h.SalaryYear =@year AND h.SalaryMonth = @month");
				if (dept.Checked)
				{
					if (ddlCity.SelectedValue != "00" && !string.IsNullOrEmpty(ddlCity.SelectedValue))
					{
						sqlQuery.Append(" AND p.`P_CITY_CODE`=@cityID ");
					}
					if (ddlDepartments.SelectedValue != "0")
					{
						sqlQuery.Append(" and h.`Dept`=@dept");
					}
					if (ddlPdept.SelectedValue != "0")
					{
						sqlQuery.Append(" AND sd.`ParentID`=@PDID ");
					}
				}
				else
				{
					sqlQuery.Append(" and h.Emp_No=@Emp_No");
				}

				sqlQuery.Append(@" UNION ALL SELECT h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'Sorter Incentive' AS  Description , extra.Value AS Amount FROM hr_employeeextras extra 
 INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=extra.Year AND h.SalaryMonth=extra.Month AND h.Emp_No=extra.emp_no
 INNER JOIN hr_subdepartment sd ON sd.`SDID`=h.`Dept`
 INNER JOIN hr_employeepersonaldetail p ON p.`EMP_NO`=h.`Emp_No`
 WHERE h.SalaryYear =@year AND h.SalaryMonth = @month AND  extra.comments like ('%Sorter%')");
				if (dept.Checked)
				{
					if (ddlCity.SelectedValue != "00" && !string.IsNullOrEmpty(ddlCity.SelectedValue))
					{
						sqlQuery.Append(" AND p.`P_CITY_CODE`=@cityID ");
					}
					if (ddlDepartments.SelectedValue != "0")
					{
						sqlQuery.Append(" and h.`Dept`=@dept");
					}
					if (ddlPdept.SelectedValue != "0")
					{
						sqlQuery.Append(" AND sd.`ParentID`=@PDID ");
					}
				}
				else
				{
					sqlQuery.Append(" and h.Emp_No=@Emp_No");
				}


				sqlQuery.Append(" GROUP BY h.`Emp_No`) AS xb WHERE Amount > 0 ORDER BY emp_no,Description   DESC;");

				List<MySqlParameter> _parameters = new List<MySqlParameter>();
				_parameters.Add(new MySqlParameter("@month", int.Parse(ddlMonth.SelectedValue)));
				_parameters.Add(new MySqlParameter("@year", int.Parse(ddlYear.SelectedValue)));
				if (dept.Checked)
				{
					_parameters.Add(new MySqlParameter("@dept", ddlDepartments.SelectedValue));
					_parameters.Add(new MySqlParameter("@cityID", ddlCity.SelectedValue));
					_parameters.Add(new MySqlParameter("@PDID", ddlPdept.SelectedValue));
				}
				else
				{
					_parameters.Add(new MySqlParameter("@emp_no", txtempcode.Text.Trim()));
				}





				DataSet _fetchedData = DAL.ExecuteDataset(DAL.GetConnection(), CommandType.Text, sqlQuery.ToString(), _parameters.ToArray());

				if (_fetchedData != null)
				{
					if (_fetchedData.Tables[0].Rows.Count > 0)
					{
						string cour_dept = "";
						cour_dept = _fetchedData.Tables[0].Rows[0]["dept"].ToString();
						cour_dept = DAL.ExecuteScalar(DAL.GetConnection(), CommandType.Text, "SELECT hd.Courier_dept  FROM `hr_subdepartment` hd WHERE hd.SDID='" + cour_dept + "'").ToString();

						/*  if (dept.Checked)
						  {
							  _fetchedData.Tables[0].AsEnumerable().Where(r => r.Field<string>("status") == "DUPLICATE" && !(new List<string> { "112", "119","125" }.Contains(StateHelper.userid))).ToList().ForEach(row => row.Delete());
							  _fetchedData.Tables[0].AcceptChanges();
							  if (_fetchedData.Tables[0].Rows.Count==0)
							  {
								  throw new ArgumentException("you are not authorized  to print duplicate vouchers.");
							  }


						  }
						  else
						  {
							  bool isPrint = _fetchedData.Tables[0].Rows[0]["status"].ToString() == "DUPLICATE" ? true : false;

							  if (isPrint && !(new List<string> { "112", "119", "125" }.Contains(StateHelper.userid)))
							  {
								  throw new ArgumentException("you are not authorized  to print duplicate voucher.");
							  }
						  }
						*/





						DataTable dt = _fetchedData.Tables[0].Copy();


						if (cour_dept == "Y")
						{
							ReportsClass rptClass = new ReportsClass(
						_fetchedData.Tables[0].Copy(),
									   @"Rpts\Salaryslip_courier.rpt",
						"Expense Voucher",
						"Leopards Courier Service Pvt. Ltd",
						(Export)ddlExport.SelectedIndex,

						Response

						);
							_fetchedData.Tables.RemoveAt(0);
							_fetchedData.Tables[0].TableName = "Allownces";
							_fetchedData.Tables[1].TableName = "Commissions";
							rptClass.SubReports = _fetchedData;
							if (ddlReceipt.SelectedValue == "1")//Without receipt
							{
								rptClass.SuppressedSections.Add(16);
								//rptClass.MainReport.ReportDefinition.Sections[1].SectionFormat.EnableNewPageAfter = false;
							}
							else
							{
								//rptClass.MainReport.ReportDefinition.Sections[1].SectionFormat.EnableNewPageAfter = true;
							}
							//int recordCount = _fetchedData.Tables[0].Rows.Count;

							rptClass.PrintReport();
						}
						else
						{
							ReportsClass rptClass = new ReportsClass(
						_fetchedData.Tables[0].Copy(),
									   @"Rpts\salaryslip.rpt",
						"Expense Voucher",
						"Leopards Courier Service Pvt. Ltd",
						(Export)ddlExport.SelectedIndex,
						Response
						);
							_fetchedData.Tables.RemoveAt(0);
							_fetchedData.Tables[0].TableName = "Allownces";
							_fetchedData.Tables[1].TableName = "Commissions";
							rptClass.SubReports = _fetchedData;
							if (ddlReceipt.SelectedValue == "1")
							{
								rptClass.SuppressedSections.Add(16);

							}
							else
							{

							}
							//anas Comment
							recordCount = dt.Rows.Count;
							message($"Total No Of Pay slip  Printed is ", false);
							rptClass.PrintReport();


						}


						if (dt != null)
						{
							if (dt.Rows.Count > 0)
							{
								using (var con = DAL.GetConnection())
								{
									foreach (DataRow drr in dt.Rows)
									{
										if (drr["status"].ToString() == "ORIGINAL")
										{
											DAL.ExecuteNonQuery(con, CommandType.Text, "INSERT INTO hr_salaryvouchers_status VALUES ('" + ddlYear.SelectedValue + "','" + ddlMonth.SelectedValue + "','" + drr["emp_no"].ToString() + "','DUPLICATE','" + StateHelper.userid + "',@date)", new MySqlParameter("@date", DateTime.Now));
										}
										else
										{
											DAL.ExecuteNonQuery(con, CommandType.Text, "update hr_salaryvouchers_status set Created_Date = CONCAT(Created_Date,'~',NOW()) where emp_no='" + drr["emp_no"].ToString() + "' and year='" + ddlYear.SelectedValue + "' and month='" + ddlMonth.SelectedValue + "'");
										}


									}
									// recordCount = dt.Rows.Count;
									//message($"Total No Of Pay slip  Printed is : {recordCount}", false);
								}


							}

						}


					}


					else
					{
						throw new ArgumentException("No Data Found.");
					}
				}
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

			message("Unknown Error", true);
		}



	}
	private void BindDepartGrid(MySqlConnection _connection)
	{
		string sqlQuery = @"
SELECT perDet.EMP_NO,perDet.NAME,perDet.F_NAME 
FROM hr_employeepersonaldetail perDet
INNER JOIN `hr_employeedepartmentdetails` dp ON dp.`Emp_No` = perDet.`EMP_NO` and dp.ToDate is Null
inner join  hr_subdepartment sd on sd.sdid=dp.`DeptCode` 
WHERE perDet.`LEFT_DATE` IS NULL AND dp.`DeptCode`= @deptID and perDet.`P_CITY_CODE`=@cityID;";
		int year = int.Parse(ddlYear.SelectedItem.Text);
		int month = int.Parse(ddlMonth.SelectedItem.Value);

		List<MySqlParameter> _list = new List<MySqlParameter>(){
		new MySqlParameter("@toDate",new DateTime(year,month,DateTime.DaysInMonth(year,month))),
		new MySqlParameter("@deptID",ddlDepartments.SelectedValue.Trim())   ,
		   new MySqlParameter("@cityID",ddlCity.SelectedValue.Trim())

		};

		var resultSet = DAL.ExecuteDataTable(_connection, CommandType.Text, sqlQuery, _list.ToArray());
		if (resultSet != null)
		{
			if (resultSet.Rows.Count > 0)
			{
				grdDepart.DataSource = resultSet;
				grdDepart.DataBind();
				departDiv.Visible = true;

			}
			else
			{
				ResetPage();
			}
		}
		else
		{
			ResetPage();
		}
	}
	protected void btnprint_Click(object sender, EventArgs e)
	{
		try
		{
			//ResetPage();
			using (var con = DAL.GetConnection())
			{
				if (dept.Checked)
				{
					BindDepartGrid(con);
				}
				else
				{
					BindEmpGrid(con, txtempcode.Text);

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
			message("Database Error", true);
		}
		catch (Exception ex)
		{
			ErrorLogger.LogError(ex);
			message("Unknown Error", true);
		}
	}




	void BindEmpGrid(MySqlConnection con, string empNo)
	{

		StringBuilder sqlQuery = new StringBuilder();
		sqlQuery.Append(@"SELECT    s.SalaryYEAR,
  s.SalaryMONTH,
  s.Emp_No,
  GetEmpCode(s.emp_no) emp_code,
  concat(CONCAT(CONVERT(s.SalaryYear,char),CONVERT(s.Salarymonth,char),right(s.Emp_No,5)),' | ',ifnull(p.Emp_WalletNumber,'N/A')) voucherno,
  GetRouteCodeWithName(s.emp_no) NAME,
p.APPOINT_DATE,
ifnull(p.Emp_WalletNumber,'N/A') as WalletNumber,
  GetRoutCode(s.emp_no) route,
  Dept,
  CONCAT(d.FullName,' (',hc.FullName,')') fullname,
  SalaryProcessedDate,
  -- BasicSalary,
currentsalary As BasicSalary,
s.SalaryAdExtraFixed as SalaryAdjustmentExtraFixed,
  WorkedDays,
  currentsalary,
  AbsentDays,
RAbsentDays,
  Absent_amt,
  OT_Amount,
  PT_Amount,
  extra_hours,
  extra_hours_amt,
  extra_days,
  extra_days_amt,
  extra_fuel,
  extra_fuel_amt,
  extra_amount,
`Extra_Amount_Taxable` ,
  Fuel_pday,
  Fuel_days,
  Fuel_Amount,
Fuel_Card_Usage,
  CommAmount,
  Allowances,
  deductions,
  Loan,
  loan_balance,
  Advance,
  Tax,
    PF,
  GrossPay,
  Total_Deduction,
  NetPay,
  CashPayment,
  amount_bank,
  amount_cash,
payment_mode,
s.Comments,'DUPLICATE' status,
p.IsExecutive

FROM hr_salaryprocessed_hdr s INNER JOIN hr_employeepersonaldetail p ON s.Emp_No=p.EMP_NO
INNER JOIN hr_employeedepartmentdetails pd ON pd.`Emp_No` = p.`EMP_NO` -- AND pd.`ToDate` IS NULL
INNER JOIN hr_subdepartment d ON d.`SDID`=pd.`DeptCode` 
INNER JOIN hr_city hc ON hc.`Code`=p.`P_CITY_CODE`



where s.Salaryyear=@year and s.Salarymonth=@month");

		sqlQuery.Append(" and s.Emp_No=@Emp_No");


		sqlQuery.Append(@"  ORDER BY pd.`Created_Date`  DESC LIMIT 1 ;SELECT d.* FROM hr_salaryprocessed_dtl d INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=d.SalaryYear AND h.SalaryMonth=d.SalaryMonth AND h.Emp_No=d.emp_no WHERE h.SalaryYear =@year
AND h.SalaryMonth = @month AND  d.Description NOT IN ('COD','DLD','Domestic Cash','Domestic Credit','Local Cash','Local Credit','DomesticDelivery','Porter','INTL','Stickers-Domestic','Stickers-Local')");



		sqlQuery.Append(" and h.Emp_No=@Emp_No");

		sqlQuery.Append(@" ORDER BY d.emp_no, d.Type DESC;SELECT d.* FROM hr_salaryprocessed_dtl d INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=d.SalaryYear AND h.SalaryMonth=d.SalaryMonth AND h.Emp_No=d.emp_no WHERE h.SalaryYear =@year
AND h.SalaryMonth = @month AND d.type='A' AND LEFT(d.Description,9) <> 'Allowance' ");



		sqlQuery.Append(" and h.Emp_No=@Emp_No ");


		sqlQuery.Append(" ORDER BY d.emp_no, d.Type DESC;");
		List<MySqlParameter> _parameters = new List<MySqlParameter>();
		_parameters.Add(new MySqlParameter("@month", int.Parse(ddlMonth.SelectedValue)));
		_parameters.Add(new MySqlParameter("@year", int.Parse(ddlYear.SelectedValue)));

		_parameters.Add(new MySqlParameter("@emp_no", empNo));



		DataSet _fetchedData = DAL.ExecuteDataset(con, CommandType.Text, sqlQuery.ToString(), _parameters.ToArray());


		var cmd = con.CreateCommand();//DAL.GetConnection()
		cmd.Parameters.AddRange(_parameters.ToArray());
		cmd.CommandText = sqlQuery.ToString();
		MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);

		_fetchedData.DataSetName = "EmployeeSalaries";
		_fetchedData.Tables[0].TableName = "SalaryHeaders";
		_fetchedData.Tables[1].TableName = "SalaryDetailsEarningsDeductions";
		_fetchedData.Tables[2].TableName = "SalaryDetailsCommissions";

		bool IsExecutiveEmp = false;
		if (_fetchedData.Tables["SalaryHeaders"] != null && _fetchedData.Tables["SalaryHeaders"].Rows.Count > 0)
		{
			IsExecutiveEmp = Convert.ToBoolean(_fetchedData.Tables["SalaryHeaders"].Rows[0]["IsExecutive"]);
			if (IsExecutiveEmp && StateHelper.user_role != "023")
			{
				_fetchedData.Tables["SalaryHeaders"].Rows.Clear();
				_fetchedData.Tables["SalaryDetailsEarningsDeductions"].Rows.Clear();
				_fetchedData.Tables["SalaryDetailsCommissions"].Rows.Clear();
			}
			else if (!IsExecutiveEmp && StateHelper.user_role == "023")
			{
				_fetchedData.Tables["SalaryHeaders"].Rows.Clear();
				_fetchedData.Tables["SalaryDetailsEarningsDeductions"].Rows.Clear();
				_fetchedData.Tables["SalaryDetailsCommissions"].Rows.Clear();
			}
		}


		_fetchedData.Tables["SalaryHeaders"].PrimaryKey = new DataColumn[] { _fetchedData.Tables[0].Columns["emp_no"] };
		_fetchedData.Tables["SalaryHeaders"].ChildRelations.Add(
			new DataColumn[] { _fetchedData.Tables["SalaryHeaders"].Columns["emp_no"] },
			new DataColumn[] { _fetchedData.Tables["SalaryDetailsEarningsDeductions"].Columns["emp_no"] }
			);

		_fetchedData.Tables["SalaryHeaders"].ChildRelations.Add(
			new DataColumn[] { _fetchedData.Tables["SalaryHeaders"].Columns["emp_no"] },
			new DataColumn[] { _fetchedData.Tables["SalaryDetailsCommissions"].Columns["emp_no"] }
			);


		//_fetchedData.Tables["SalaryDetailsEarningsDeductions"].PrimaryKey=new DataColumn[]{
		//    _fetchedData.Tables["SalaryDetailsEarningsDeductions"].Columns["emp_no"],
		//    _fetchedData.Tables["SalaryDetailsEarningsDeductions"].Columns["year"],
		//    _fetchedData.Tables["SalaryDetailsEarningsDeductions"].Columns["month"],
		//    _fetchedData.Tables["SalaryDetailsEarningsDeductions"].Columns["deduction_Type"],
		//    _fetchedData.Tables["SalaryDetailsEarningsDeductions"].Columns["type"],
		//    _fetchedData.Tables["SalaryDetailsEarningsDeductions"].Columns["description"]

		//};

		_fetchedData.Tables["SalaryDetailsCommissions"].PrimaryKey = new DataColumn[]{
			_fetchedData.Tables["SalaryDetailsCommissions"].Columns["emp_no"],
			_fetchedData.Tables["SalaryDetailsCommissions"].Columns["Salaryyear"],
			_fetchedData.Tables["SalaryDetailsCommissions"].Columns["Salarymonth"],
			_fetchedData.Tables["SalaryDetailsCommissions"].Columns["type"],
			_fetchedData.Tables["SalaryDetailsCommissions"].Columns["description"]


		};

		//  _fetchedData.WriteXml(Server.MapPath("emp.xml"));
		//  _fetchedData.WriteXmlSchema(Server.MapPath("empSchema.xml"));

		XmlSerializer serializer = new XmlSerializer(typeof(EmployeeSalaries));

		EmployeeSalaries empSalary = null;


		using (MemoryStream _stream = new MemoryStream())
		{
			_fetchedData.WriteXml(_stream);
			_stream.Position = 0;
			empSalary = (EmployeeSalaries)serializer.Deserialize(_stream);
		}

		DataTable dtEarnings = new DataTable("Earnings");
		dtEarnings.Columns.Add("Name", typeof(object));
		dtEarnings.Columns.Add("Value", typeof(object));


		DataTable dtDeductions = new DataTable("Deductions");
		dtDeductions.Columns.Add("Name", typeof(object));
		dtDeductions.Columns.Add("Value", typeof(object));




		if (empSalary != null)
		{

			if (empSalary.SalaryHeaders != null)
			{
				if (empSalary.SalaryHeaders.Count() == 1)
				{
					tblSalary.Visible = true;
					var sal = empSalary.SalaryHeaders[0];


					if (sal.fullname.Contains("courier"))
					{
						lblCharges.InnerText = "Charges Of";
					}
					else
					{
						lblCharges.InnerText = "Salary Of";
					}
					dtEarnings.Rows.Add(sal.fullname.Contains("courier") ? "Delivery Charges" : "Basic Salary", (object)sal.BasicSalary.ToString("F2"));
					// dtEarnings.Rows.Add("Allowance", (object)sal.Allowances.ToString("F2"));


					//var adDeductions = empSalary.SalaryDetailsEarningsDeductions;

					//foreach (var ad in adDeductions)
					//{

					//    var amount = ad.type == "A" || ad.type == "E" || ad.type == "D"
					//                ? (object)ad.Amount.ToString().ToCurrencyString() // Format as currency
					//                : (object)0; // If no matching type, set amount to 0


					//    dtEarnings.Rows.Add(ad.Description, amount);
					//}

					var adDeductions = empSalary.SalaryDetailsEarningsDeductions;

					foreach (var ad in adDeductions)
					{

						if (ad.type == "A")
						{

							var amount = ad.type == "A" || ad.type == "E" || ad.type == "D"
										? (object)ad.Amount.ToString().ToCurrencyString() // Format as currency
										: (object)0; // If no matching type, set amount to 0


							dtEarnings.Rows.Add(ad.Description, amount);
						}
					}












					dtEarnings.Rows.Add("Other Extras & Incentive", (object)sal.PT_Amount.ToString("F2"));
					//dtEarnings.Rows.Add("Salary Adjustment Fixed", (object)sal.SalaryAdjustmentExtraFixed.ToString("F2"));
					//dtEarnings.Rows.Add("Extra Days", string.Format("{0:F2} ({1:F2})", (object) sal.extra_days_amt, sal.extra_days));
					//dtEarnings.Rows.Add("Extra Hours", string.Format("{0:F2} ({1:F2})", (object) sal.extra_hours_amt, sal.extra_hours));//(object)sal.extra_hours);
					//dtEarnings.Rows.Add("Extra Fuel", string.Format("{0:F2} ({1:F2})", (object) sal.extra_fuel_amt, sal.extra_fuel));//(object)sal.extra_fuel_amt);

					//double res = SubtractValues(Convert.ToDouble(sal.SalaryAdjustmentExtraFixed) ,Convert.ToDouble(sal.extra_amount));
					//if (res <0)
					//{
					//    res = res * -1;
					//}

					//double res = Convert.ToDouble(sal.extra_amount);
					//if (res < 0)
					//{
					//    res = res * -1;
					//}



					double res = 0;
					decimal otherFixed = OtherFixedExtras(empNo);
					double diff = SubtractValues(Convert.ToDouble(sal.SalaryAdjustmentExtraFixed), Convert.ToDouble(sal.extra_amount));

					// Check if the difference is approximately zero after rounding
					if (Math.Round(diff, 2) == 0) // Adjust the rounding precision as per your need
					{
						res = SubtractValues(Convert.ToDouble(sal.SalaryAdjustmentExtraFixed), Convert.ToDouble(sal.extra_amount));
						// Uncomment this if you want to handle negative values
						// if (res < 0)
						// {
						//    res = res * -1;
						// }
					}
					else
					{
						res = Convert.ToDouble(sal.extra_amount);
						if (res < 0)
						{
							res = res * -1;
						}
					}

					// Calculate the Extra Amount
					var extraAmount = res;
					//if (extraAmount < 0)
					//{
					//    extraAmount = 0.00;
					//}

					// Add the Extra Amount row
					//dtEarnings.Rows.Add("Extra Amount", extraAmount.ToString("F2"));

					// Add the Other Fixed Extras row
					//dtEarnings.Rows.Add("Other Fixed Extras", otherFixed.ToString("F2"));

					//dtEarnings.Rows.Add("Extra Amount",(object)sal.extra_amount);
					//dtEarnings.Rows.Add("Extra Amount", res.ToString("F2"));
					//dtEarnings.Rows.Add("Other Fixed Extras", otherFixed.ToString("F2"));
					//dtEarnings.Rows.Add("Taxable Extra Amount",(object)sal.Extra_Amount_Taxable.ToString("F2"));

					//if (empSalary.SalaryDetailsEarningsDeductions != null)
					//{
					//    if (empSalary.SalaryDetailsEarningsDeductions.Count() > 0)
					//    {
					//        DataTable dtAd = new DataTable();
					//        dtAd.Columns.Add("Name", typeof(object));
					//        dtAd.Columns.Add("Earning", typeof(object));
					//        dtAd.Columns.Add("Deduction", typeof(object));
					//        var adDeductions = empSalary.SalaryDetailsEarningsDeductions;

					//        foreach (var ad in adDeductions)
					//        {
					//            dtAd.Rows.Add(ad.Description, ad.type == "A" || ad.type == "E" ? (object)ad.Amount.ToString().ToCurrencyString() : (object)0, ad.type == "D" ? (object)ad.Amount.ToString().ToCurrencyString() : (object)0);
					//        }
					//        grdAllownceDeductioin.DataSource = dtAd;
					//        grdAllownceDeductioin.DataBind();


					//        grdAllownceDeductioin.FooterRow.Cells[1].Text = adDeductions.Where(a => a.type == "A" || a.type == "E").Sum(a => a.Amount).ToString().ToCurrencyString();
					//        grdAllownceDeductioin.FooterRow.Cells[1].Font.Bold = true;
					//        grdAllownceDeductioin.FooterRow.Cells[1].Font.Size = FontUnit.Medium;

					//        grdAllownceDeductioin.FooterRow.Cells[2].Text = adDeductions.Where(a => a.type == "D").Sum(a => a.Amount).ToString().ToCurrencyString(); ;
					//        grdAllownceDeductioin.FooterRow.Cells[2].Font.Bold = true;
					//        grdAllownceDeductioin.FooterRow.Cells[2].Font.Size = FontUnit.Medium;




					//    }
					//    else
					//    {
					//        grdAllownceDeductioin.DataSource = null;
					//        grdAllownceDeductioin.DataBind();
					//    }
					//}




					DataTable dtFMode = DAL.ExecuteDataTable(DAL.GetConnection(), CommandType.Text, "SELECT Fuel_Mode FROM `hr_employeefueldetails` WHERE Emp_no = '" + empNo + "' AND ToDate IS NULL;");

					bool IsShowDays = dtFMode != null && dtFMode.Rows.Count > 0 ? dtFMode.Rows[0][0].ToString() == "PD" ? true : false : false;



					dtEarnings.Rows.Add(IsShowDays ? "Fuel Per Day" : "Fuel", sal.Fuel_Amount > 0 && IsShowDays ? (object)(string.Format("({0:F2} Days) {1:F2}", sal.Fuel_days.ToString("F2"), sal.Fuel_Amount.ToString("F2"))) : (object)sal.Fuel_Amount.ToString("F2"));
					dtEarnings.Rows.Add("Commission", (object)sal.CommAmount.ToString("F2"));

					dtEarnings.Rows.Add("PF Adjustment", (object)sal.CashPayment.ToString("F2"));


					grdEarnings.DataSource = dtEarnings;
					grdEarnings.DataBind();
					grdEarnings.FooterRow.Cells[0].Text = "Gross Earnings";
					grdEarnings.FooterRow.Cells[0].Font.Bold = true;
					grdEarnings.FooterRow.Cells[0].Font.Size = FontUnit.Medium;

					grdEarnings.FooterRow.Cells[1].Font.Bold = true;
					grdEarnings.FooterRow.Cells[1].Font.Size = FontUnit.Medium;


					var grossEarningsAmount = (sal.currentsalary
						+ sal.extra_hours_amt
						+ sal.extra_days_amt
						+ sal.extra_fuel_amt
						 + sal.Fuel_Amount + sal.CommAmount
						 + sal.Allowances + sal.PT_Amount + sal.CashPayment


						 + sal.SalaryAdjustmentExtraFixed
						 + sal.Extra_Amount_Taxable);
					grdEarnings.FooterRow.Cells[1].Text = (grossEarningsAmount + Convert.ToDecimal(res)).ToString("F2").ToCurrencyString();

					//grdEarnings.FooterRow.Cells[1].Text =
					//    grossEarningsAmount.ToString("F2").ToCurrencyString();
					;

					dtDeductions.Rows.Add("Absents/Rule Absents", sal.Absent_amt > 0 ? (string.Format("({0}+{1} Days) {2}", sal.AbsentDays.ToString("F2"), sal.RAbsentDays.ToString("F2"), sal.Absent_amt.ToString("F2"))) : (object)sal.Absent_amt.ToString("F2"));
					//dtDeductions.Rows.Add("Loan",sal.Loan);
					dtDeductions.Rows.Add("Loan", string.Format("{0} ({1})", (object)sal.Loan.ToString("F2"), "Rem-Bal " + sal.loan_balance.ToString("F2")));
					dtDeductions.Rows.Add("Advance", sal.Advance.ToString("F2"));
					dtDeductions.Rows.Add("Tax", sal.Tax.ToString("F2"));
					dtDeductions.Rows.Add("EOBI Emp Contribution", sal.PF.ToString("F2"));
					dtDeductions.Rows.Add("PF Emp Contribution", sal.Fuel_Card_Usage.ToString("F2"));
					var aadDeductions = empSalary.SalaryDetailsEarningsDeductions;

					foreach (var ad in aadDeductions)
					{

						if (ad.type == "D") // Health  Insurance Deductions Shoes 
						{

							var amount = ad.type == "A" || ad.type == "E" || ad.type == "D"
										? (object)ad.Amount.ToString().ToCurrencyString()
										: (object)0;


							dtDeductions.Rows.Add(ad.Description, amount);
						}
					}

					dtDeductions.Rows.Add("Other Deductions", sal.deductions.ToString("F2"));

					grdDeductions.DataSource = dtDeductions;
					grdDeductions.DataBind();

					grdDeductions.FooterRow.Cells[0].Text = "Gross Deductions";
					grdDeductions.FooterRow.Cells[0].Font.Bold = true;
					grdDeductions.FooterRow.Cells[0].Font.Size = FontUnit.Medium;



					var grossDeductionAmount = (sal.Absent_amt + sal.Loan + sal.Advance + sal.PF
						+ sal.deductions + sal.Tax + sal.Fuel_Card_Usage);
					grdDeductions.FooterRow.Cells[1].Text =

						grossDeductionAmount.ToString().ToCurrencyString();

					grdDeductions.FooterRow.Cells[1].Font.Bold = true;
					grdDeductions.FooterRow.Cells[1].Font.Size = FontUnit.Medium;


					lblName.Text = sal.NAME;
					lblEmpNo.Text = sal.Emp_No;
					lblDepartment.Text = sal.fullname;
					//lblChargesOF.Text = sal.SalaryMONTH.ToString();
					string monthYear = GetMonthYear(Convert.ToInt32(ddlMonth.SelectedValue), Convert.ToInt32(ddlYear.SelectedValue));
					lblChargesOF.Text = monthYear;
					//  lblChargesOF.Text = System.Globalization.DateTimeFormatInfo.CurrentInfo.GetAbbreviatedMonthName(Convert.ToInt32(sal.SalaryMONTH));

					lblAppointDate.Text = sal.APPOINT_DATE.ToString("dd/MM/yyyy");
					lblVoucherNo.Text = sal.voucherno;
					// lblWalletNumber.Text = sal.WalletNumber;

					// for Recipt 
					Name.Text = sal.NAME;
					EmpNo.Text = sal.Emp_No;
					department.Text = sal.fullname;
					AppointmentDate.Text = sal.APPOINT_DATE.ToString("dd/MM/yyyy");
					Voucher.Text = sal.voucherno;
					Salary.Text = monthYear;
					GrossEarningLabel.Text = (grossEarningsAmount + Convert.ToDecimal(res)).ToString("F2").ToCurrencyString();
					GrossDeductionLabel.Text = grossDeductionAmount.ToString().ToCurrencyString();
					NetSalaryLabel.Text = ((grossEarningsAmount - grossDeductionAmount + Convert.ToDecimal(res)))
						.ToString().ToCurrencyString();

					/* 
                     Round({@gross_earnings}-{@gross_deductions}) 
                     */
					lblNetPayable.Text = ((grossEarningsAmount - grossDeductionAmount + Convert.ToDecimal(res)))
						.ToString().ToCurrencyString();
					lblNetPayableInWords.Text =
						string.Format("{0} Only", LCS.NumberToWords(
					   long.Parse(Math.Round((grossEarningsAmount - grossDeductionAmount + Convert.ToDecimal(res))).ToString()))).ToTitleCase();
					lblBankCheque.Text = sal.amount_bank.ToString().ToCurrencyString();
					lblNetPayableInWords.Text = "";
					lblCashAmount.Text = (Convert.ToDecimal(lblNetPayable.Text.Replace(",", "")) - sal.amount_bank)
	 .ToString("F2").ToCurrencyString();

					//if (empSalary.SalaryDetailsEarningsDeductions != null)
					//{
					//    if (empSalary.SalaryDetailsEarningsDeductions.Count() > 0)
					//    {
					//        DataTable dtAd = new DataTable();
					//        dtAd.Columns.Add("Name", typeof(object));
					//        dtAd.Columns.Add("Earning", typeof(object));
					//        dtAd.Columns.Add("Deduction", typeof(object));
					//        var adDeductions = empSalary.SalaryDetailsEarningsDeductions;

					//        foreach (var ad in adDeductions)
					//        {
					//            dtAd.Rows.Add(ad.Description, ad.type == "A" || ad.type == "E" ? (object)ad.Amount.ToString().ToCurrencyString() : (object)0, ad.type == "D" ? (object)ad.Amount.ToString().ToCurrencyString() : (object)0);
					//        }
					//        grdAllownceDeductioin.DataSource = dtAd;
					//        grdAllownceDeductioin.DataBind();


					//        grdAllownceDeductioin.FooterRow.Cells[1].Text = adDeductions.Where(a => a.type == "A" || a.type == "E").Sum(a => a.Amount).ToString().ToCurrencyString();
					//        grdAllownceDeductioin.FooterRow.Cells[1].Font.Bold = true;
					//        grdAllownceDeductioin.FooterRow.Cells[1].Font.Size = FontUnit.Medium;

					//        grdAllownceDeductioin.FooterRow.Cells[2].Text = adDeductions.Where(a => a.type == "D").Sum(a => a.Amount).ToString().ToCurrencyString(); ;
					//        grdAllownceDeductioin.FooterRow.Cells[2].Font.Bold = true;
					//        grdAllownceDeductioin.FooterRow.Cells[2].Font.Size = FontUnit.Medium;
					//    }
					//    else
					//    {
					//        grdAllownceDeductioin.DataSource = null;
					//        grdAllownceDeductioin.DataBind();
					//    }
					//}
					//if(empSalary.SalaryDetailsCommissions != null)
					//{

					//    if(empSalary.SalaryDetailsCommissions.Count() > 0)
					//    {
					//        DataTable dtAd = new DataTable();
					//        dtAd.Columns.Add("Name",typeof(object));
					//        dtAd.Columns.Add("Value",typeof(object));

					//        var adCommissions = empSalary.SalaryDetailsCommissions;

					//        foreach(var ad in adCommissions)
					//        {
					//            dtAd.Rows.Add(ad.Description,ad.Amount.ToString().ToCurrencyString());
					//        }
					//        grdCommissions.DataSource = dtAd;
					//        grdCommissions.DataBind();


					//        grdCommissions.FooterRow.Cells[0].Text = "Total";
					//        grdCommissions.FooterRow.Cells[0].Font.Bold = true;
					//        grdCommissions.FooterRow.Cells[0].Font.Size = FontUnit.Medium;

					//        grdCommissions.FooterRow.Cells[1].Text = adCommissions.Sum(a => a.Amount).ToString().ToCurrencyString();
					//        grdCommissions.FooterRow.Cells[1].Font.Bold = true;
					//        grdCommissions.FooterRow.Cells[1].Font.Size = FontUnit.Medium;



					//    }
					//    else
					//    {
					//        grdCommissions.DataSource = null;
					//        grdCommissions.DataBind();
					//    }
				}

			}
			else
			{
				message("No records found", true);
			}

			grdDeductions.Height = grdEarnings.Height;

		}
		else
		{
			tblSalary.Visible = false;
			message("No records found", true);
		}

		//        else
		//{
		//    tblSalary.Visible = false;
		//    message("No records found", true);
	}
	public double SubtractValues(double value1, double value2)
	{
		return value1 - value2;
	}
	public static string GetMonthYear(int monthNumber, int year)
	{
		// Validate that monthNumber is between 1 and 12
		if (monthNumber < 1 || monthNumber > 12)
		{
			throw new ArgumentOutOfRangeException(nameof(monthNumber), "Month number must be between 1 and 12.");
		}

		// Validate the year (optional)
		if (year < 1 || year > 9999)
		{
			throw new ArgumentOutOfRangeException(nameof(year), "Year must be a positive integer.");
		}

		// Get the month name using DateTime and CultureInfo
		DateTime date = new DateTime(year, monthNumber, 1); // Use the provided year and month
		string monthName = date.ToString("MMMM", CultureInfo.InvariantCulture);

		// Combine month name and year
		return $"{monthName} {year}";
	}

	public decimal OtherFixedExtras(string empno)
	{
		// Validate the employee number length
		if (empno.Length != 14)
			throw new ArgumentException("The employee number must be exactly 14 characters long.", nameof(empno));

		decimal OtherExtraFixed = 0m;

		using (var _connection = DAL.GetConnection())
		{
			// Define the query with parameter placeholders
			string query = @"Select GetOtherFixedExtras(@EmpNo)";


			// Define parameters
			var parameters = new[]
			{
			new MySqlParameter("@EmpNo", MySqlDbType.VarChar) { Value = empno }
		};

			// Execute the query and convert the result to decimal
			var result = DAL.ExecuteScalar(_connection, CommandType.Text, query, parameters);
			if (result != null)
			{
				OtherExtraFixed = Convert.ToDecimal(result);
			}

			return OtherExtraFixed;
		}
	}

	private void ResetPage()
	{
		lblName.Text = "";
		lblDepartment.Text = "";
		lblAppointDate.Text = "";
		lblEmpNo.Text = "";
		lblChargesOF.Text = "";
		lblVoucherNo.Text = "";
		//lblWalletNumber.Text = "";

		lblNetPayable.Text = "";
		lblNetPayableInWords.Text = "";
		lblBankCheque.Text = "";
		lblCashAmount.Text = "";

		lblCharges.InnerText = "";

		RebindGrids();
		grdDepart.DataSource = null;
		grdDepart.DataBind();

		departDiv.Visible = false;
		tblSalary.Visible = false;


	}
	private void RebindGrids()
	{
		//grdAllownceDeductioin.DataSource = null;
		//grdAllownceDeductioin.DataBind();

		//grdCommissions.DataSource = null;
		//grdCommissions.DataBind();

		grdDeductions.DataSource = null;
		grdDeductions.DataBind();

		grdEarnings.DataSource = null;
		grdEarnings.DataBind();


	}

	protected void btnreset_Click(object sender, EventArgs e)
	{
		Response.Redirect(Request.RawUrl);

	}
	//public void bindCombo(DropDownList ddl)
	//{
	//    ddl.Items.Clear();
	//    DataTable dt = null;
	//    if (ddl.ID == ddlDepartments.ID)
	//    {

	//        dt = LCS.GetDepartments(DAL.GetConnection(), true);
	//    }

	//    ddl.DataSource = dt;
	//    ddl.DataTextField = dt.Columns[1].ToString();
	//    ddl.DataValueField = dt.Columns[0].ToString();
	//    ddl.DataBind();
	//}
	public void bindCombo(DropDownList ddl)
	{
		ddl.Items.Clear();
		DataTable dt = null;
		if (ddl.ID == ddlDepartments.ID)
		{

			dt = LCS.GetDepartments(DAL.GetConnection(), true);
		}

		ddl.DataSource = dt;
		ddl.DataTextField = dt.Columns[1].ToString();
		ddl.DataValueField = dt.Columns[0].ToString();
		ddl.DataBind();
	}

	protected void dept_CheckedChanged(object sender, EventArgs e)
	{
		lblvouchertype.InnerText = "City";
		btnUpload.Text = "Export Pay Slips";
		//ddldept.SelectedValue = "00";
		ddlZone.Visible = true;
		lblzone.Visible = true;
		ddlDepartments.Visible = true;
		ddlCity.Visible = true;
		txtempdesc.Visible = false;
		txtempcode.Visible = false;
		//    rfvdept.Enabled = true;
		rowLocation.Visible = true;
		rowPdept.Visible = true;
		rfvCity.Enabled = true;
		rfvemp.Enabled = false;
		rowdept.Visible = true;
		btnUpload.Enabled = StateHelper.user_role == "021" ? false : true;
		txtempdesc.Enabled = StateHelper.user_role == "021" ? false : true;
	}
	protected void emp_CheckedChanged(object sender, EventArgs e)
	{
		btnUpload.Text = "Export Pay Slip";
		lblvouchertype.InnerText = "Employee";
		txtempdesc.Text = "";
		txtempcode.Text = "";
		ddlDepartments.Visible = false;
		ddlCity.Visible = false;
		ddlZone.Visible = false;
		lblzone.Visible = false;
		txtempdesc.Visible = true;
		txtempcode.Visible = true;
		rowPdept.Visible = false;
		rowLocation.Visible = false;
		//   rfvdept.Enabled = false;
		rfvCity.Enabled = false;
		rfvemp.Enabled = true;
		rowdept.Visible = false;
		btnUpload.Enabled = StateHelper.user_role == "021" ? false : true;
		txtempdesc.Enabled = StateHelper.user_role == "021" ? false : true;
	}
	protected void txtempdesc_TextChanged(object sender, EventArgs e)
	{
		try
		{
			string[] result = LCS.SplitString(txtempdesc.Text.Trim());
			if (result != null)
			{
				if (result.Length == 2)
				{


					if (result[0].Split('~').Count() == 2)
					{
						if (LCS.CheckEmployeeExistence(result[0].Split('~')[1], result[1]))
						{
							txtempdesc.Text = result[0].Split('~')[1];
							txtempcode.Text = result[1];
							ddlExport.Focus();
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
		txtempdesc.Clear();
		txtempcode.Clear();
		txtempdesc.Focus();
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
	//[WebMethod, System.Web.Script.Services.ScriptMethodAttribute()]
	//private static CascadingDropDownNameValue[] GetCities(string knownCategoryValues, string category)
	//{

	//    List<CascadingDropDownNameValue> _cities = new List<CascadingDropDownNameValue>();

	//    using (var con = DAL.GetConnection())
	//    {
	//        var reader = DAL.ExecuteReader(con, CommandType.Text, string.Format(@"SELECT Code, FullName  FROM hr_city where Code in ({0})", StateHelper.usercities));
	//        while (reader.Read())
	//        {
	//            _cities.Add(new CascadingDropDownNameValue(reader["FullName"].ToString(), reader["CODE"].ToString()));
	//        }
	//    }


	//    return _cities.ToArray();

	//}



	protected void BindZones()
	{
		using (var con = DAL.GetConnection())
		{
			DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text,
				$"SELECT CODE, FullName FROM hr_regionalzones WHERE CODE IN (SELECT RZoneCode FROM hr_city WHERE CODE IN ({StateHelper.usercities}))");

			DataRow row = dt.NewRow();
			row["FullName"] = "All";
			row["Code"] = "-1";
			dt.Rows.InsertAt(row, 0);



			ddlZone.DataTextField = "FullName";
			ddlZone.DataValueField = "Code";
			ddlZone.DataSource = dt;
			ddlZone.DataBind();


		}
	}

	protected void BindCities()
	{
		string selectedZoneId = ddlZone.SelectedValue;
		DataTable citiesData;

		if (selectedZoneId == "-1")
		{
			using (var con = DAL.GetConnection())
			{
				string query = string.Empty;


				query = @"SELECT Code, FullName FROM hr_city c";
				DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, query);
				DataRow row = dt.NewRow();
				row["FullName"] = "-- Please Select --";
				row["Code"] = "0";
				dt.Rows.InsertAt(row, 0);


				ddlCity.DataTextField = "FullName";
				ddlCity.DataValueField = "Code";
				ddlCity.DataSource = dt;
				ddlCity.DataBind();


			}
		}
		else
		{
			// Fetch cities for the selected zone
		}

		//ddlCity.DataSource = citiesData;
		//ddlCity.DataTextField = "CityName";
		//ddlCity.DataValueField = "CityID";
		//ddlCity.DataBind();
		//ddlCity.Items.Insert(0, new ListItem("-- Select City --", "0"));
	}



	[WebMethod, System.Web.Script.Services.ScriptMethodAttribute()]
	public static CascadingDropDownNameValue[] GetZones()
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
	protected void getCity()
	{
		using (var con = DAL.GetConnection())
		{
			string query = string.Empty;

			if (ddlZone.SelectedValue == "-1") // All zones
			{
				query = string.Format(@"SELECT Code, FullName FROM hr_city c
                        INNER JOIN lcs_user_location ul ON ul.city_code = c.Code
                        WHERE ul.userid = '{0}'", StateHelper.userid);
			}
			else
			{
				query = string.Format(@"SELECT Code, FullName FROM hr_city c
                        INNER JOIN lcs_user_location ul ON ul.city_code = c.Code
                        WHERE c.RZoneCode = {0} AND ul.userid = '{1}'", ddlZone.SelectedValue, StateHelper.userid);
			}

			DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, query);

			DataRow row = dt.NewRow();
			row["FullName"] = "-- Please Select --";
			row["Code"] = "0";
			dt.Rows.InsertAt(row, 0);

			ddlCity.DataTextField = "FullName";
			ddlCity.DataValueField = "Code";
			ddlCity.DataSource = dt;
			ddlCity.DataBind();
		}
	}







	protected void ddlZone_SelectedIndexChanged(object sender, EventArgs e)
	{
		getCity();
	}
	private void BindParentDept()
	{
		using (var con = DAL.GetConnection())
		{

			var ParentDeptList = DAL.ExecuteDataTable(con, CommandType.Text, " SELECT PDID, PDName FROM hr_parentdepartment ");

			DataRow row = ParentDeptList.NewRow();

			row[1] = "Please Select";
			row[0] = "0";
			ParentDeptList.Rows.InsertAt(row, 0);

			ddlPdept.DataTextField = "PDName";
			ddlPdept.DataValueField = "PDID";
			ddlPdept.DataSource = ParentDeptList;
			ddlPdept.DataBind();


		}
	}
	private void BindSubDept()
	{
		using (var con = DAL.GetConnection())
		{

			var SubDeptList = LCS.GetSubDepartmentsByID(con, Convert.ToInt32(ddlPdept.SelectedValue.Trim()), true);


			ddlDepartments.DataTextField = "FullName";
			ddlDepartments.DataValueField = "SDID";
			ddlDepartments.DataSource = SubDeptList;
			ddlDepartments.DataBind();


		}
	}

	[WebMethod, System.Web.Script.Services.ScriptMethodAttribute()]
	public static CascadingDropDownNameValue[] GetDepartments(string knownCategoryValues, string category)
	{

		List<CascadingDropDownNameValue> _departmentsList = new List<CascadingDropDownNameValue>();
		string sqlQuery = @"SELECT d.Code,d.fullname DeptName FROM hr_department d INNER JOIN hr_city c ON d.city_id=c.code where d.city_id in (" + StateHelper.usercities + ") and d.city_id=@cityID order by d.fullname asc ";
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

	protected void ddlPdept_SelectedIndexChanged(object sender, EventArgs e)
	{
		BindSubDept();
	}



	private void BindLocations(string cityCode)
	{
		string query = @"
        SELECT loc.LocationID, loc.LocationName
        FROM lcs_setup.opsfacilityhub HubL
        INNER JOIN lcs_setup.locations Loc ON loc.LocationID = HubL.ErpLocationId
        WHERE loc.IsDeleted = 0 
          AND loc.CityID = (
              SELECT ct.station_id 
              FROM lcs_hr.hr_city ct 
              WHERE ct.Code = @cityCode
          );";

		using (var con = DAL.GetConnection())
		{
			var dt = DAL.ExecuteDataTable(con, CommandType.Text, query,
				new MySqlParameter("@cityCode", cityCode));

			ddlLocation.DataSource = dt;
			ddlLocation.DataTextField = "LocationName";
			ddlLocation.DataValueField = "LocationID";
			ddlLocation.DataBind();

			ddlLocation.Items.Insert(0, new ListItem("-- Select Location --", "0"));
		}
	}




	//    [WebMethod, System.Web.Script.Services.ScriptMethodAttribute()]
	//    public static CascadingDropDownNameValue[] GetLocations(string knownCategoryValues, string category)
	//    {

	//        List<CascadingDropDownNameValue> _LocationList = new List<CascadingDropDownNameValue>();
	//        string sqlQuery = @"
	//SELECT loc.`LocationID`,loc.`LocationName` FROM lcs_setup.`opsfacilityhub` HubL
	//INNER JOIN lcs_setup.`locations` Loc ON loc.`LocationID` = HubL.`ErpLocationId`
	//WHERE loc.`IsDeleted` = 0 AND loc.`CityID` = (SELECT ct.`station_id` FROM lcs_hr.`hr_city` ct WHERE ct.`Code` = @cityID );";
	//        var cityCode = CascadingDropDown.ParseKnownCategoryValuesString(knownCategoryValues);
	//        using (var con = DAL.GetConnection())
	//        {
	//            var reader = DAL.ExecuteReader(con, CommandType.Text, sqlQuery, new MySqlParameter("@cityID", cityCode["city"]));
	//            while (reader.Read())
	//            {
	//                _LocationList.Add(new CascadingDropDownNameValue(reader["LocationName"].ToString(), reader["LocationID"].ToString()));

	//            }
	//        }


	//        return _LocationList.ToArray();

	//    }


	protected void ddlCity_SelectedIndexChanged(object sender, EventArgs e)
	{
		string selectedCityCode = ddlCity.SelectedValue;
		if (selectedCityCode != "0")
		{
			BindLocations(selectedCityCode);
		}
		else
		{
			ddlLocation.Items.Clear();
			ddlLocation.Items.Insert(0, new ListItem("-- Select Location --", "0"));
		}
	}



	protected void temp_CheckedChange(object sender, EventArgs e)
	{
		dept.Checked = false; ;
		emp.Checked = false;
		lblvouchertype.InnerText = "City";
		btnUpload.Text = "Export Pay Slips";
		//ddldept.SelectedValue = "00";
		ddlZone.Visible = true;
		lblzone.Visible = true;
		ddlDepartments.Visible = false;
		ddlCity.Visible = true;
		txtempdesc.Visible = false;
		txtempcode.Visible = false;
		//    rfvdept.Enabled = true;
		rowLocation.Visible = false;
		rowPdept.Visible = false;
		rfvCity.Enabled = true;
		rfvemp.Enabled = false;
		rowdept.Visible = false;
		btnUpload.Enabled = StateHelper.user_role == "021" ? false : true;
		txtempdesc.Enabled = StateHelper.user_role == "021" ? false : true;
	}









	//protected void Cash_CheckedChanged(object sender,EventArgs e)
	//{



	//    btnUpload.Enabled = StateHelper.user_role == "021" ? false : true;

	//    lblCashAmount.Visible = true;
	//    Cash.Visible = true;

	//    lblBankCheque.Visible = false;
	//    BankCheck.Visible = false;
	//    Bank.Checked = false;
	//    btnUpload.Visible = false;
	//    ResetPage();
	//}
	//    protected void Bank_CheckedChanged(object sender, EventArgs e)
	//    {
	//        ddlZone.Visible = false;
	//        lblBankCheque.Visible = true;
	//        lblCashAmount.Visible = false;

	//        BankCheck.Visible = true;
	//        btnUpload.Enabled = StateHelper.user_role == "021" ? false : true;
	//        Cash.Checked = false;
	//        cashlabel.Visible = false;
	//        btnUpload.Visible = false;
	//        ResetPage();
	//    }

}




/// <remarks/>
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
[System.Xml.Serialization.XmlRootAttribute(Namespace = "", IsNullable = false)]
public partial class EmployeeSalaries
{

	private EmployeeSalariesSalaryHeaders[] salaryHeadersField;

	private EmployeeSalariesSalaryDetailsEarningsDeductions[] salaryDetailsEarningsDeductionsField;

	private EmployeeSalariesSalaryDetailsCommissions[] salaryDetailsCommissionsField;

	/// <remarks/>
	[System.Xml.Serialization.XmlElementAttribute("SalaryHeaders")]
	public EmployeeSalariesSalaryHeaders[] SalaryHeaders
	{
		get
		{
			return this.salaryHeadersField;
		}
		set
		{
			this.salaryHeadersField = value;
		}
	}

	/// <remarks/>
	[System.Xml.Serialization.XmlElementAttribute("SalaryDetailsEarningsDeductions")]
	public EmployeeSalariesSalaryDetailsEarningsDeductions[] SalaryDetailsEarningsDeductions
	{
		get
		{
			return this.salaryDetailsEarningsDeductionsField;
		}
		set
		{
			this.salaryDetailsEarningsDeductionsField = value;
		}
	}

	/// <remarks/>
	[System.Xml.Serialization.XmlElementAttribute("SalaryDetailsCommissions")]
	public EmployeeSalariesSalaryDetailsCommissions[] SalaryDetailsCommissions
	{
		get
		{
			return this.salaryDetailsCommissionsField;
		}
		set
		{
			this.salaryDetailsCommissionsField = value;
		}
	}
}

/// <remarks/>
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class EmployeeSalariesSalaryHeaders
{

	private ushort yEARField;

	private byte mONTHField;

	private string emp_NoField;

	private string emp_codeField;

	private string vouchernoField;

	private string nAMEField;
	private DateTime APPOINT_DATEField;

	private string Emp_WalletNumber;

	private string routeField;

	private string deptField;

	private string fullnameField;

	private System.DateTime salaryProcessedDateField;

	private decimal basicSalaryField;

	private decimal SalaryAdjExtraFixed;

	private byte workedDaysField;

	private decimal currentsalaryField;

	private byte absentDaysField;

	private byte rAbsentDaysField;

	private decimal absent_amtField;

	private decimal oT_AmountField;

	private decimal pT_AmountField;

	private decimal extra_hoursField;

	private decimal extra_hours_amtField;

	private decimal extra_daysField;

	private decimal extra_days_amtField;

	private decimal extra_fuelField;

	private decimal extra_fuel_amtField;

	private decimal extra_amountField;

	private decimal Extra_Amount_TaxableField;

	private decimal fuel_pdayField;

	private byte fuel_daysField;

	private decimal fuel_AmountField;

	private decimal commAmountField;

	private decimal allowancesField;

	private decimal deductionsField;

	private decimal loanField;

	private decimal loan_balanceField;

	private decimal advanceField;
	private decimal PFField;
	private decimal taxField;
	private decimal fuelCard;

	private decimal grossPayField;

	private decimal total_DeductionField;

	private decimal netPayField;

	private decimal cashPaymentField;

	private decimal amount_bankField;

	private decimal amount_cashField;

	private string payment_modeField;

	private string commentsField;

	private string statusField;

	/// <remarks/>
	public ushort YEAR
	{
		get
		{
			return this.yEARField;
		}
		set
		{
			this.yEARField = value;
		}
	}

	/// <remarks/>
	public byte SalaryMONTH
	{
		get
		{
			return this.mONTHField;
		}
		set
		{
			this.mONTHField = value;
		}
	}

	/// <remarks/>
	public string Emp_No
	{
		get
		{
			return this.emp_NoField;
		}
		set
		{
			this.emp_NoField = value;
		}
	}

	/// <remarks/>
	public string emp_code
	{
		get
		{
			return this.emp_codeField;
		}
		set
		{
			this.emp_codeField = value;
		}
	}

	/// <remarks/>
	public string voucherno
	{
		get
		{
			return this.vouchernoField;
		}
		set
		{
			this.vouchernoField = value;
		}
	}
	public string WalletNumber
	{
		get
		{
			return this.Emp_WalletNumber;
		}
		set
		{
			this.Emp_WalletNumber = value;
		}
	}

	/// <remarks/>
	public string NAME
	{
		get
		{
			return this.nAMEField;
		}
		set
		{
			this.nAMEField = value;
		}
	}


	public DateTime APPOINT_DATE
	{
		get
		{
			return APPOINT_DATEField;
		}
		set
		{
			APPOINT_DATEField = value;
		}
	}


	/// <remarks/>
	public string route
	{
		get
		{
			return this.routeField;
		}
		set
		{
			this.routeField = value;
		}
	}

	/// <remarks/>
	public string Dept
	{
		get
		{
			return this.deptField;
		}
		set
		{
			this.deptField = value;
		}
	}

	/// <remarks/>
	public string fullname
	{
		get
		{
			return this.fullnameField;
		}
		set
		{
			this.fullnameField = value;
		}
	}

	/// <remarks/>
	public System.DateTime SalaryProcessedDate
	{
		get
		{
			return this.salaryProcessedDateField;
		}
		set
		{
			this.salaryProcessedDateField = value;
		}
	}

	/// <remarks/>
	public decimal BasicSalary
	{
		get
		{
			return this.basicSalaryField;
		}
		set
		{
			this.basicSalaryField = value;
		}
	}


	public decimal SalaryAdjustmentExtraFixed
	{
		get
		{
			return this.SalaryAdjExtraFixed;
		}
		set
		{
			this.SalaryAdjExtraFixed = value;
		}
	}
	/// <remarks/>
	public byte WorkedDays
	{
		get
		{
			return this.workedDaysField;
		}
		set
		{
			this.workedDaysField = value;
		}
	}

	/// <remarks/>
	public decimal currentsalary
	{
		get
		{
			return this.currentsalaryField;
		}
		set
		{
			this.currentsalaryField = value;
		}
	}

	/// <remarks/>
	public byte AbsentDays
	{
		get
		{
			return this.absentDaysField;
		}
		set
		{
			this.absentDaysField = value;
		}
	}

	/// <remarks/>
	public byte RAbsentDays
	{
		get
		{
			return this.rAbsentDaysField;
		}
		set
		{
			this.rAbsentDaysField = value;
		}
	}

	/// <remarks/>
	public decimal Absent_amt
	{
		get
		{
			return this.absent_amtField;
		}
		set
		{
			this.absent_amtField = value;
		}
	}

	/// <remarks/>
	public decimal OT_Amount
	{
		get
		{
			return this.oT_AmountField;
		}
		set
		{
			this.oT_AmountField = value;
		}
	}

	/// <remarks/>
	public decimal PT_Amount
	{
		get
		{
			return this.pT_AmountField;
		}
		set
		{
			this.pT_AmountField = value;
		}
	}

	/// <remarks/>
	public decimal extra_hours
	{
		get
		{
			return this.extra_hoursField;
		}
		set
		{
			this.extra_hoursField = value;
		}
	}

	/// <remarks/>
	public decimal extra_hours_amt
	{
		get
		{
			return this.extra_hours_amtField;
		}
		set
		{
			this.extra_hours_amtField = value;
		}
	}

	/// <remarks/>
	public decimal extra_days
	{
		get
		{
			return this.extra_daysField;
		}
		set
		{
			this.extra_daysField = value;
		}
	}

	/// <remarks/>
	public decimal extra_days_amt
	{
		get
		{
			return this.extra_days_amtField;
		}
		set
		{
			this.extra_days_amtField = value;
		}
	}

	/// <remarks/>
	public decimal extra_fuel
	{
		get
		{
			return this.extra_fuelField;
		}
		set
		{
			this.extra_fuelField = value;
		}
	}

	/// <remarks/>
	public decimal extra_fuel_amt
	{
		get
		{
			return this.extra_fuel_amtField;
		}
		set
		{
			this.extra_fuel_amtField = value;
		}
	}

	/// <remarks/>
	public decimal extra_amount
	{
		get
		{
			return this.extra_amountField;
		}
		set
		{
			this.extra_amountField = value;
		}
	}
	public decimal Extra_Amount_Taxable
	{
		get
		{
			return this.Extra_Amount_TaxableField;
		}
		set
		{
			this.Extra_Amount_TaxableField = value;
		}
	}
	/// <remarks/>
	public decimal Fuel_pday
	{
		get
		{
			return this.fuel_pdayField;
		}
		set
		{
			this.fuel_pdayField = value;
		}
	}

	/// <remarks/>
	public byte Fuel_days
	{
		get
		{
			return this.fuel_daysField;
		}
		set
		{
			this.fuel_daysField = value;
		}
	}

	/// <remarks/>
	public decimal Fuel_Amount
	{
		get
		{
			return this.fuel_AmountField;
		}
		set
		{
			this.fuel_AmountField = value;
		}
	}

	/// <remarks/>
	public decimal CommAmount
	{
		get
		{
			return this.commAmountField;
		}
		set
		{
			this.commAmountField = value;
		}
	}

	/// <remarks/>
	public decimal Allowances
	{
		get
		{
			return this.allowancesField;
		}
		set
		{
			this.allowancesField = value;
		}
	}

	/// <remarks/>
	public decimal deductions
	{
		get
		{
			return this.deductionsField;
		}
		set
		{
			this.deductionsField = value;
		}
	}

	/// <remarks/>
	public decimal Loan
	{
		get
		{
			return this.loanField;
		}
		set
		{
			this.loanField = value;
		}
	}

	/// <remarks/>
	public decimal loan_balance
	{
		get
		{
			return this.loan_balanceField;
		}
		set
		{
			this.loan_balanceField = value;
		}
	}

	/// <remarks/>
	public decimal Advance
	{
		get
		{
			return this.advanceField;
		}
		set
		{
			this.advanceField = value;
		}
	}

	/// <remarks/>
	public decimal Tax
	{
		get
		{
			return this.taxField;
		}
		set
		{
			this.taxField = value;
		}
	}
	public decimal PF
	{
		get
		{
			return this.PFField;
		}
		set
		{
			this.PFField = value;
		}
	}

	public decimal Fuel_Card_Usage
	{
		get
		{
			return this.fuelCard;
		}
		set
		{
			this.fuelCard = value;
		}
	}
	/// <remarks/>
	public decimal GrossPay
	{
		get
		{
			return this.grossPayField;
		}
		set
		{
			this.grossPayField = value;
		}
	}

	/// <remarks/>
	public decimal Total_Deduction
	{
		get
		{
			return this.total_DeductionField;
		}
		set
		{
			this.total_DeductionField = value;
		}
	}

	/// <remarks/>
	public decimal NetPay
	{
		get
		{
			return this.netPayField;
		}
		set
		{
			this.netPayField = value;
		}
	}

	/// <remarks/>
	public decimal CashPayment
	{
		get
		{
			return this.cashPaymentField;
		}
		set
		{
			this.cashPaymentField = value;
		}
	}

	/// <remarks/>
	public decimal amount_bank
	{
		get
		{
			return this.amount_bankField;
		}
		set
		{
			this.amount_bankField = value;
		}
	}

	/// <remarks/>
	public decimal amount_cash
	{
		get
		{
			return this.amount_cashField;
		}
		set
		{
			this.amount_cashField = value;
		}
	}

	/// <remarks/>
	public string payment_mode
	{
		get
		{
			return this.payment_modeField;
		}
		set
		{
			this.payment_modeField = value;
		}
	}

	/// <remarks/>
	public string Comments
	{
		get
		{
			return this.commentsField;
		}
		set
		{
			this.commentsField = value;
		}
	}

	/// <remarks/>
	public string status
	{
		get
		{
			return this.statusField;
		}
		set
		{
			this.statusField = value;
		}
	}
}

/// <remarks/>
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class EmployeeSalariesSalaryDetailsEarningsDeductions
{

	private ushort yearField;

	private byte monthField;

	private string emp_noField;

	private string descriptionField;

	private decimal amountField;

	private string deduction_TypeField;

	private string typeField;

	/// <remarks/>
	public ushort Year
	{
		get
		{
			return this.yearField;
		}
		set
		{
			this.yearField = value;
		}
	}

	/// <remarks/>
	public byte Month
	{
		get
		{
			return this.monthField;
		}
		set
		{
			this.monthField = value;
		}
	}

	/// <remarks/>
	public string emp_no
	{
		get
		{
			return this.emp_noField;
		}
		set
		{
			this.emp_noField = value;
		}
	}

	/// <remarks/>
	public string Description
	{
		get
		{
			return this.descriptionField;
		}
		set
		{
			this.descriptionField = value;
		}
	}

	/// <remarks/>
	public decimal Amount
	{
		get
		{
			return this.amountField;
		}
		set
		{
			this.amountField = value;
		}
	}

	/// <remarks/>
	public string Deduction_Type
	{
		get
		{
			return this.deduction_TypeField;
		}
		set
		{
			this.deduction_TypeField = value;
		}
	}

	/// <remarks/>
	public string type
	{
		get
		{
			return this.typeField;
		}
		set
		{
			this.typeField = value;
		}
	}
}

/// <remarks/>
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class EmployeeSalariesSalaryDetailsCommissions
{

	private ushort yearField;

	private byte monthField;

	private string emp_noField;

	private string descriptionField;
	private string test;

	private decimal amountField;

	private string typeField;

	/// <remarks/>
	public ushort Year
	{
		get
		{
			return this.yearField;
		}
		set
		{
			this.yearField = value;
		}
	}

	/// <remarks/>
	public byte Month
	{
		get
		{
			return this.monthField;
		}
		set
		{
			this.monthField = value;
		}
	}

	/// <remarks/>
	public string emp_no
	{
		get
		{
			return this.emp_noField;
		}
		set
		{
			this.emp_noField = value;
		}
	}

	/// <remarks/>
	public string Description
	{
		get
		{
			return this.descriptionField;
		}
		set
		{
			this.descriptionField = value;
		}
	}



	/// <remarks/>
	public decimal Amount
	{
		get
		{
			return this.amountField;
		}
		set
		{
			this.amountField = value;
		}
	}

	/// <remarks/>
	public string type
	{
		get
		{
			return this.typeField;
		}
		set
		{
			this.typeField = value;
		}
	}
}


