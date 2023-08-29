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

                    GetData();
                    buttonscheck();
                    // bindCombo(ddldept);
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

    protected void btnsave_Click(object sender, EventArgs e)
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
Round(BasicSalary,0) as BasicSalary,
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
                if(!string.IsNullOrEmpty(ddlLocation.SelectedValue) && ddlLocation.SelectedValue!="0")
                {
                    sqlQuery.Append(" AND elul.`LocationId`='" + ddlLocation.SelectedValue + "' ");
                }

                if(ddlCity.SelectedValue!="00" && !string.IsNullOrEmpty(ddlCity.SelectedValue))
                {
                    sqlQuery.Append(" AND p.`P_CITY_CODE`=@cityID ");
                }

                if (ddlDepartments.SelectedValue != "0")
                {
                    sqlQuery.Append(" and dept=@dept");
                }
                if(ddlPdept.SelectedValue !="0")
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
            sqlQuery.Append(@" UNION ALL SELECT h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'Local DLD' AS  Description , hc.LOCAL_DLD AS Amount FROM hr_commissionprocess hc 
 INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=hc.Year AND h.SalaryMonth=hc.Month AND h.Emp_No=hc.emp_no
 INNER JOIN hr_subdepartment sd ON sd.`SDID` = h.`Dept`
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
            sqlQuery.Append(@" UNION ALL SELECT h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'Domestic Delivery' AS  Description , hc.DomesticDelivery AS Amount FROM hr_commissionprocess hc 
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
            sqlQuery.Append(@" UNION ALL SELECT h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'COD' AS  Description , hc.COD AS Amount FROM hr_commissionprocess hc 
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
            sqlQuery.Append(@" UNION ALL SELECT h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'Overnight' AS  Description , hc.OVERNIGHT AS Amount FROM hr_commissionprocess hc 
 INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=hc.Year AND h.SalaryMonth=hc.Month AND h.Emp_No=hc.emp_no
 INNER JOIN hr_subdepartment sd ON sd.`SDID` = h.`Dept`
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
            sqlQuery.Append(@" UNION ALL SELECT h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'Leopards Box' AS  Description , hc.YB1KG + hc.YB2KG + hc.YB5KG + hc.YB10KG + hc.YB15KG + hc.YB25KG AS Amount FROM hr_commissionprocess hc 
 INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=hc.Year AND h.SalaryMonth=hc.Month AND h.Emp_No=hc.emp_no
INNER JOIN hr_subdepartment sd ON sd.sdid =  h.dept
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
            sqlQuery.Append(@" UNION ALL SELECT h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'Flayer' AS  Description , hc.FLAYER AS Amount FROM hr_commissionprocess hc 
 INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=hc.Year AND h.SalaryMonth=hc.Month AND h.Emp_No=hc.emp_no
 INNER JOIN hr_subdepartment sd ON sd.`SDID`=h.`Dept`
 INNER JOIN hr_employeepersonaldetail p ON p.`EMP_NO`= h.`Emp_No`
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
            sqlQuery.Append(@" UNION ALL SELECT h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'Economy' AS  Description , hc.DETAIN AS Amount FROM hr_commissionprocess hc 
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
            sqlQuery.Append(@" UNION ALL SELECT h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'Overland Cash Booking' AS  Description , hc.OVERLAND AS Amount FROM hr_commissionprocess hc 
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

            sqlQuery.Append(@" UNION ALL SELECT h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'Giftwift' AS  Description , hc.LOVELINE AS Amount FROM hr_commissionprocess hc 
 INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=hc.Year AND h.SalaryMonth=hc.Month AND h.Emp_No=hc.emp_no
 INNER JOIN hr_subdepartment sd ON sd.`SDID`= h.`Dept`
 INNER JOIN hr_employeepersonaldetail p ON p.`EMP_NO` =  h.`Emp_No`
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

            sqlQuery.Append(@" UNION ALL SELECT h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'Overland Proper Dispatch ' AS  Description , hc.OLE_Dispatch_Proper AS Amount FROM hr_commissionprocess hc 
 INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=hc.Year AND h.SalaryMonth=hc.Month AND h.Emp_No=hc.emp_no
 INNER JOIN hr_subdepartment sd ON sd.`SDID` = h.`Dept`
INNER JOIN hr_employeepersonaldetail p ON p.`EMP_NO` = h.`Emp_No`
 WHERE h.SalaryYear =@year AND h.SalaryMonth = @month");
            if (dept.Checked)
            {
              if  (ddlCity.SelectedValue != "00" && !string.IsNullOrEmpty(ddlCity.SelectedValue))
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

            sqlQuery.Append(@" UNION ALL SELECT h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'Overland Transit Dispatch' AS  Description , hc.OLE_Transit_Dispatch AS Amount FROM hr_commissionprocess hc 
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

            sqlQuery.Append(@" UNION ALL SELECT h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'Overland Dest Arrival' AS  Description , hc.OLE_Delivery_OPS AS Amount FROM hr_commissionprocess hc 
 INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=hc.Year AND h.SalaryMonth=hc.Month AND h.Emp_No=hc.emp_no
 INNER JOIN hr_subdepartment sd  ON sd.`SDID` = h.`Dept`
 INNER JOIN hr_employeepersonaldetail p ON p.`EMP_NO`= h.`Emp_No`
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

            sqlQuery.Append(@" UNION ALL SELECT h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'Overland Delivery' AS  Description , hc.OLE_Delivery AS Amount FROM hr_commissionprocess hc 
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

            sqlQuery.Append(@" UNION ALL 
 SELECT  h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'MOFA_OTO' AS  Description , hc.`MOFA_OTO` AS Amount
 FROM hr_commissionprocess hc 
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

            sqlQuery.Append(@" UNION ALL
 SELECT  h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'MOFA_OTD' AS  Description , hc.`MOFA_OTD` AS Amount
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

            sqlQuery.Append(@" UNION ALL
 SELECT  h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'RBI Incentive' AS  Description , 
(hc.`CEB_UpTo_2Kg`+hc.`CEB_Above_2Kg`+hc.`Cor_Economy_Booking`+hc.`Cor_Ole_Booking`+hc.`CASH_EXP_BKG_UpTo_2Kg`+hc.`CASH_EXP_BKG_Above_2Kg`+
hc.`CASH_Leop_BOX_Above_2Kg`  + hc.`CASH_Economy_Booking` + hc.`CASH_OLE_Booking`) AS Amount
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


            // insurance Com
            sqlQuery.Append(@" UNION ALL
  SELECT  h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'Insurance Comission' AS  Description , 
(hc.Insurance_Com) AS Amount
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



            sqlQuery.Append(@" UNION ALL SELECT h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'Adjustment' AS  Description , IFNULL(adj.Amount,0) AS Amount 
FROM hr_commissionprocess hc 
 INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=hc.Year AND h.SalaryMonth=hc.Month AND h.Emp_No=hc.emp_no
 INNER JOIN hr_subdepartment sd ON sd.`SDID`= h.`Dept`
 INNER JOIN hr_employeepersonaldetail p ON p.`EMP_NO` = h.`Emp_No`
 LEFT JOIN `hr_empcommadjdtl` adj ON adj.`Emp_No` = hc.`emp_no` AND adj.`Month` = @month AND adj.year = @year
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
        Response.Redirect(Request.RawUrl);

    }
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

    [WebMethod, System.Web.Script.Services.ScriptMethodAttribute()]
    public static CascadingDropDownNameValue[] GetLocations(string knownCategoryValues, string category)
    {

        List<CascadingDropDownNameValue> _LocationList = new List<CascadingDropDownNameValue>();
        string sqlQuery = @"
SELECT loc.`LocationID`,loc.`LocationName` FROM lcs_setup.`opsfacilityhub` HubL
INNER JOIN lcs_setup.`locations` Loc ON loc.`LocationID` = HubL.`ErpLocationId`
WHERE loc.`IsDeleted` = 0 AND loc.`CityID` = (SELECT ct.`station_id` FROM lcs_hr.`hr_city` ct WHERE ct.`Code` = @cityID );";
        var cityCode = CascadingDropDown.ParseKnownCategoryValuesString(knownCategoryValues);
        using (var con = DAL.GetConnection())
        {
            var reader = DAL.ExecuteReader(con, CommandType.Text, sqlQuery, new MySqlParameter("@cityID", cityCode["city"]));
            while (reader.Read())
            {
                _LocationList.Add(new CascadingDropDownNameValue(reader["LocationName"].ToString(), reader["LocationID"].ToString()));

            }
        }


        return _LocationList.ToArray();

    }


    protected void ddlCity_SelectedIndexChanged(object sender, EventArgs e)
    {
       
    }
}