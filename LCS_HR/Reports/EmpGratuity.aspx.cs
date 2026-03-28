using System;
using System.Data;
using System.Collections.Generic;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Web.Services;
using AjaxControlToolkit;


public partial class Reports_EmpGratuity : System.Web.UI.Page
{

    //int Year;
    //int Month;


    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {

        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Gratuity Report";
        DataRow dr = LCS.checkrights("004", "002", "013"); page_id = "004002013";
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


                    buttonscheck();
                    BindParentDept();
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

    //    protected void btnsave_Click(object sender, EventArgs e)
    //    {

    //        try
    //        {

    //            string criteria = "''";
    //            string sqlQuery = string.Empty;

    //            if (rdActive.Checked)
    //            {
    //                sqlQuery = @"SELECT tblGR.*,(tblGR.GratuityLoan - tblGR.GratuityLoanDeduction) AS GratuityAmountBalance 
    //    ,(tblGR.GratuityAmount-(tblGR.GratuityLoan - tblGR.GratuityLoanDeduction)) AS NetGratuityAmountPayable FROM 
    //    (
    //    SELECT `Emp_no`,`Name`,`NIC_NO`,DATE(APPOINT_DATE) AS APPOINT_DATE, City,Dept
    //    ,GratuityApplicableDate,CONCAT(WYears,' Years, ',WMonths,' Months, ',WDays,' Days') AS WorkingYears
    //    ,BasicSalary
    //    -- ,CAST(((BasicSalary*WYears) + ((BasicSalary/12)*WMonths) + ((BasicSalary/12)/30)*WDays) AS DECIMAL(18,2)) AS GratuityAmount
    //    ,CAST( (BasicSalary * IF(WMonths < 6, WYears, WYears + 1)) AS DECIMAL(18,2)) AS GratuityAmount
    //    ,IFNULL(LoanAmount,0) AS GratuityLoan
    //    ,GratuityLoanDeduction
    //    FROM (
    //    SELECT p.`EMP_NO`,p.`NAME`,p.`NIC_NO`
    //    ,p.`APPOINT_DATE`,'' AS GratuityApplicableDate
    //    /*
    //    ,IF(p.`APPOINT_DATE`<='2015-01-01',TIMESTAMPDIFF(YEAR, '2015-01-01', NOW()),TIMESTAMPDIFF(YEAR, p.`APPOINT_DATE`, NOW())) AS WYears
    //    ,IF(p.`APPOINT_DATE`<='2015-01-01',MOD(TIMESTAMPDIFF(MONTH, '2015-01-01', NOW()), 12),MOD(TIMESTAMPDIFF(MONTH, p.`APPOINT_DATE`, NOW()), 12)) AS WMonths
    //    ,IF(p.`APPOINT_DATE`<='2015-01-01',FLOOR( TIMESTAMPDIFF( DAY, '2015-01-01', NOW() ) % 30.4 ),FLOOR( TIMESTAMPDIFF( DAY, p.`APPOINT_DATE`, NOW() ) % 30.4 )) AS WDays
    //    */
    //    ,( SELECT EXTRACT(YEAR FROM FROM_DAYS(TO_DAYS(NOW()) - TO_DAYS(IF(p.`APPOINT_DATE`<='2015-01-01','2015-01-01',p.`APPOINT_DATE`)) + TO_DAYS(STR_TO_DATE('1600-01-01', '%Y-%m-%d')))) - 1600) AS WYears
    //    , ( SELECT EXTRACT(MONTH FROM FROM_DAYS(TO_DAYS(NOW()) - TO_DAYS(IF(p.`APPOINT_DATE`<='2015-01-01','2015-01-01',p.`APPOINT_DATE`)) + TO_DAYS(STR_TO_DATE('1600-01-01', '%Y-%m-%d')))) - 1 ) AS WMonths
    //    , ( SELECT EXTRACT(DAY FROM FROM_DAYS(TO_DAYS(NOW()) - TO_DAYS(IF(p.`APPOINT_DATE`<='2015-01-01','2015-01-01',p.`APPOINT_DATE`)) + TO_DAYS(STR_TO_DATE('1600-01-01', '%Y-%m-%d')))) - 1 ) AS WDays


    //    -- ,(SELECT `NewBasic`(p.`EMP_NO`,NOW())) AS `BasicSalary`
    //    -- ,p.`NewBasicSalary` as BasicSalary
    //, CASE 
    //    WHEN p.IsExecutive = 1 THEN NewBasic_exec(p.`EMP_NO`, NOW())
    //    ELSE p.`NewBasicSalary`
    //END AS BasicSalary

    //    ,pd.`PDName` AS Dept
    //    , d.`FullName` AS Sub_Dept
    //    ,cty.FullName AS City
    //     ,IFNULL(SUM(lr.`RequestAmount`),0)    AS LoanAmount
    //    ,(SELECT IFNULL(SUM(ld.`DeductionAmount`),0)   FROM `hr_employeeloandeduction` ld WHERE ld.`Emp_No` = p.`EMP_NO` AND ld.`LoanCode` = '008') AS GratuityLoanDeduction
    //    FROM `hr_employeepersonaldetail` p
    //    INNER JOIN hr_employeedepartmentdetails dp ON dp.`Emp_No` = p.`EMP_NO` AND dp.`ToDate` IS NULL
    //    INNER JOIN hr_subdepartment d ON d.`SDID` = dp.`DeptCode` 
    //    INNER JOIN hr_parentdepartment pd ON pd.`PDID`=d.`ParentID`
    //    INNER JOIN `hr_city` cty ON cty.Code = p.P_city_Code
    //    INNER JOIN `hr_employeetype` t ON t.`Code`=p.`EMPLOYEE_TYPE`
    //     LEFT JOIN `hr_employeeloanrequest` lr ON lr.`Emp_No` = p.`EMP_NO` AND lr.`Status` = 'A'  AND lr.`LoanCode` IN ('008','009')
    //    WHERE  p.`LEFT_DATE` IS NULL AND p.`EMP_STATUS`='A' AND p.`JobTypeId` = 1 AND p.`IsExecutive` = @exec  AND t.`FullName` IN ('Permanent Head Office', 'Permanent Zonal Employee')";
    //            }



    //            else if (rdLeft.Checked)
    //            {
    //                sqlQuery = @"SELECT tblGR.*,(tblGR.GratuityLoan - tblGR.GratuityLoanDeduction) AS GratuityAmountBalance 
    //    ,(tblGR.GratuityAmount-(tblGR.GratuityLoan - tblGR.GratuityLoanDeduction)) AS NetGratuityAmountPayable FROM 
    //    (
    //    SELECT `Emp_no`,`Name`,`NIC_NO`,DATE(APPOINT_DATE) AS APPOINT_DATE, City,Dept
    //    ,GratuityApplicableDate,CONCAT(WYears,' Years, ',WMonths,' Months, ',WDays,' Days') AS WorkingYears
    //    ,BasicSalary
    //    -- ,CAST(((BasicSalary*WYears) + ((BasicSalary/12)*WMonths) + ((BasicSalary/12)/30)*WDays) AS DECIMAL(18,2)) AS GratuityAmount
    //    ,CAST( (BasicSalary * IF(WMonths < 6, WYears, WYears + 1)) AS DECIMAL(18,2)) AS GratuityAmount
    //    ,IFNULL(LoanAmount,0) AS GratuityLoan
    //    ,GratuityLoanDeduction
    //    FROM (
    //    SELECT p.`EMP_NO`,p.`NAME`,p.`NIC_NO`
    //    ,p.`APPOINT_DATE`,DATE_FORMAT(p.LEFT_DATE, '%d-%b-%Y')  AS GratuityApplicableDate

    //    /*
    //    ,IF(p.`APPOINT_DATE`<='2015-01-01',TIMESTAMPDIFF(YEAR, '2015-01-01', NOW()),TIMESTAMPDIFF(YEAR, p.`APPOINT_DATE`, NOW())) AS WYears
    //    ,IF(p.`APPOINT_DATE`<='2015-01-01',MOD(TIMESTAMPDIFF(MONTH, '2015-01-01', NOW()), 12),MOD(TIMESTAMPDIFF(MONTH, p.`APPOINT_DATE`, NOW()), 12)) AS WMonths
    //    ,IF(p.`APPOINT_DATE`<='2015-01-01',FLOOR( TIMESTAMPDIFF( DAY, '2015-01-01', NOW() ) % 30.4 ),FLOOR( TIMESTAMPDIFF( DAY, p.`APPOINT_DATE`, NOW() ) % 30.4 )) AS WDays
    //    */


    //-- Working Years
    //,(SELECT EXTRACT(YEAR FROM FROM_DAYS(
    //    TO_DAYS(IF(p.IsExecutive = 1, '2024-09-25 00:00:00', NOW())) - TO_DAYS(IF(p.`APPOINT_DATE` <= '2015-01-01', '2015-01-01', p.`APPOINT_DATE`)) + TO_DAYS(STR_TO_DATE('1600-01-01', '%Y-%m-%d'))
    //)) - 1600) AS WYears,

    //-- Working Months
    //(SELECT EXTRACT(MONTH FROM FROM_DAYS(
    //    TO_DAYS(IF(p.IsExecutive = 1, '2024-09-25 00:00:00', NOW())) - TO_DAYS(IF(p.`APPOINT_DATE` <= '2015-01-01', '2015-01-01', p.`APPOINT_DATE`)) + TO_DAYS(STR_TO_DATE('1600-01-01', '%Y-%m-%d'))
    //)) - 1) AS WMonths,

    //-- Working Days
    //(SELECT EXTRACT(DAY FROM FROM_DAYS(
    //    TO_DAYS(IF(p.IsExecutive = 1, '2024-09-25 00:00:00', NOW())) - TO_DAYS(IF(p.`APPOINT_DATE` <= '2015-01-01', '2015-01-01', p.`APPOINT_DATE`)) + TO_DAYS(STR_TO_DATE('1600-01-01', '%Y-%m-%d'))
    //)) - 1) AS WDays


    //    -- ,(SELECT `NewBasic`(p.`EMP_NO`,NOW())) AS `BasicSalary`
    //    ,p.`NewBasicSalary` as BasicSalary
    //    , IFNULL((SELECT CONCAT(city.ShortName,'-',hd.FullName) FROM hr_employeedepartmentdetails deptDet INNER JOIN hr_department hd ON deptDet.DeptCode = hd.Code INNER JOIN hr_city city ON hd.city_id = city.Code WHERE p.EMP_NO=deptDet.EMP_NO 

    //     ORDER BY deptDet.Created_Date DESC
    //    LIMIT 1),'NILL')  AS Dept
    //    ,cty.FullName AS City
    //     ,IFNULL(SUM(lr.`RequestAmount`),0)    AS LoanAmount
    //    ,(SELECT IFNULL(SUM(ld.`DeductionAmount`),0)   FROM `hr_employeeloandeduction` ld WHERE ld.`Emp_No` = p.`EMP_NO` AND ld.`LoanCode` = '008') AS GratuityLoanDeduction
    //    FROM `hr_employeepersonaldetail` p
    //    /*INNER JOIN hr_employeedepartmentdetails dp ON dp.`Emp_No` = p.`EMP_NO`  
    //    INNER JOIN `hr_department` d ON d.`Code` = dp.`DeptCode`*/ 
    //    INNER JOIN `hr_city` cty ON cty.Code = p.P_city_Code
    //    INNER JOIN `hr_employeetype` t ON t.`Code`=p.`EMPLOYEE_TYPE`
    //     LEFT JOIN `hr_employeeloanrequest` lr ON lr.`Emp_No` = p.`EMP_NO` AND lr.`Status` = 'A'  AND lr.`LoanCode` IN ('008','009')
    //    WHERE  p.`LEFT_DATE` IS NOT NULL AND p.`LEFT_DATE` >= '2019-11-15'
    //    AND p.`JobTypeId` = 1 AND p.`IsExecutive` = @exec AND t.`FullName` IN ('Permanent Head Office', 'Permanent Zonal Employee')";
    //            }






    //            List<MySqlParameter> _params = new List<MySqlParameter>();
    //            using (var con = DAL.GetConnection())
    //            {

    //                _params.Add(new MySqlParameter("@exec", StateHelper.user_role == "023" ? "1" : "0"));
    //                if (ddlCity.SelectedValue.Trim() != "" && dept.Checked)
    //                {
    //                    sqlQuery += " AND p.`P_CITY_CODE` = @cityID";
    //                    _params.Add(new MySqlParameter("@cityID", ddlCity.SelectedValue.Trim()));
    //                }

    //                else if (ddlCity.SelectedValue.Trim() == "" && dept.Checked)
    //                {
    //                    sqlQuery += "  AND p.`P_CITY_CODE` in (SELECT city_code FROM `lcs_user_location` WHERE Userid = '" + StateHelper.userid + "')";
    //                }


    //                if (dept.Checked)
    //                {
    //                    if (!string.IsNullOrEmpty(ddlPdept.SelectedValue) && ddlPdept.SelectedValue != "0")
    //                    {
    //                        if (rdActive.Checked)
    //                        {
    //                            sqlQuery += " AND d.`ParentID` =  @pdid ";
    //                        }
    //                        _params.Add(new MySqlParameter("@pdid", ddlPdept.SelectedValue.Trim()));
    //                    }

    //                    if (!string.IsNullOrEmpty(ddlDepartments.SelectedValue))
    //                    {
    //                        if (ddlDepartments.SelectedValue.Trim() != "")
    //                        {
    //                            if (rdLeft.Checked)
    //                            {
    //                                sqlQuery += " AND d.`Code` =  @deptCode";
    //                            }
    //                            else
    //                            {
    //                                sqlQuery += " AND d.`SDID` =  @deptCode";
    //                            }
    //                            _params.Add(new MySqlParameter("@deptCode", ddlDepartments.SelectedValue.Trim()));
    //                        }
    //                    }
    //                }
    //                else if (emp.Checked)
    //                {
    //                    if (!string.IsNullOrEmpty(txtempdesc.Text.ToString()))
    //                    {
    //                        sqlQuery += " AND p.Emp_no = @empNo   ";
    //                        _params.Add(new MySqlParameter("@empNo", txtempcode.Text.ToString()));
    //                    }
    //                }

    //                if (!emp.Checked)
    //                {
    //                    sqlQuery += "  GROUP BY p.`EMP_NO` ";
    //                }
    //                //if (rdLeft.Checked && emp.Checked)
    //                //{
    //                //    sqlQuery += "  ";
    //                //}


    //                sqlQuery += "  ) AS xb WHERE xb.WYears > 0 ORDER BY NIC_NO ) AS tblGR;";


    //                var resultSet = DAL.ExecuteDataTable(con, CommandType.Text, sqlQuery, _params.ToArray());


    //                if (resultSet != null)
    //                {
    //                    if (resultSet.Rows.Count == 0)
    //                    {
    //                        throw new ArgumentException("No records found may be he is part time employee");
    //                    }
    //                }
    //                else
    //                {
    //                    throw new ArgumentException("No records found");
    //                }

    //                if (ddlExport.SelectedValue != "1")
    //                {


    //                    ReportsClass rptClass = new ReportsClass(
    //                        resultSet,
    //                        @"Rpts\EmpGratuityReport.rpt",
    //                        "Gratuity Report",
    //                        "Leopards Courier Service Pvt. Ltd",
    //                        (Export)Convert.ToInt32(ddlExport.SelectedValue),
    //                        Response
    //                        );
    //                    if (dept.Checked)
    //                    {

    //                        criteria += (ddlCity.SelectedItem.Text.Trim()).ToNewLine();

    //                        //criteria += (ddlDepartments.SelectedItem.Text.Trim()).ToNewLine();
    //                        if (ddlDepartments != null && ddlDepartments.SelectedItem != null)
    //                        {
    //                            criteria += (ddlDepartments.SelectedItem.Text.Trim()).ToNewLine();
    //                        }
    //                        else
    //                        {
    //                            criteria += "Department: Not Selected".ToNewLine();
    //                        }

    //                        rptClass.Criteria = criteria;
    //                    }
    //                    rptClass.PrintReport();
    //                }
    //                else
    //                {
    //                    resultSet.Columns["GratuityApplicableDate"].ColumnName = "LEFT_DATE";
    //                    resultSet.Columns["GratuityAmountBalance"].ColumnName = "Balance_Gratuity_Loan";
    //                    resultSet = LCS.SetColumnsOrder(resultSet, new string[] { "Emp_no", "Name", "NIC_NO", "APPOINT_DATE", "LEFT_DATE", "City", "Dept" });
    //                    LCS.ExportToExcel(resultSet, Response, "Gratuity Report", Context, "", "");
    //                }

    //            }


    //        }
    //        catch (ArgumentException ex)
    //        {


    //            message(ex.Message, true);
    //        }
    //        catch (MySqlException ex)
    //        {
    //            ErrorLogger.LogError(ex);
    //            message("Database Error", true);

    //        }
    //        catch (Exception ex)
    //        {
    //            ErrorLogger.LogError(ex);
    //            message("Unknown Error", true);

    //        }


    //    }

    protected void btnsave_Click(object sender, EventArgs e)
    {
        try
        {
            string criteria = "''";
            string sqlQuery = string.Empty;
            //Working Condition


            if (rdActive.Checked)
            {
                sqlQuery = @"SELECT tblGR.*,(tblGR.GratuityLoan - tblGR.GratuityLoanDeduction) AS GratuityAmountBalance 
            ,(tblGR.GratuityAmount-(tblGR.GratuityLoan - tblGR.GratuityLoanDeduction)) AS NetGratuityAmountPayable FROM 
            (
            SELECT `Emp_no`,`Name`,`NIC_NO`,DATE(APPOINT_DATE) AS APPOINT_DATE, City,Dept
            ,GratuityApplicableDate,CONCAT(WYears,' Years, ',WMonths,' Months, ',WDays,' Days') AS WorkingYears
            ,BasicSalary
            ,CAST( (BasicSalary * IF(WMonths < 6, WYears, WYears + 1)) AS DECIMAL(18,2)) AS GratuityAmount
            ,IFNULL(LoanAmount,0) AS GratuityLoan
            ,GratuityLoanDeduction
            FROM (
            SELECT p.`EMP_NO`,p.`NAME`,p.`NIC_NO`
            ,p.`APPOINT_DATE`,'' AS GratuityApplicableDate

-- Define Start Date (applies to both types)
-- IF p.APPOINT_DATE <= '2015-01-01', then use '2015-01-01', else use p.APPOINT_DATE

-- Define End Date:
-- If Executive => '2024-09-25'
-- Else => NOW()

,(
    SELECT EXTRACT(YEAR FROM FROM_DAYS(
        TO_DAYS(
            CASE 
                WHEN p.isExecutive = 1 THEN '2024-09-25'
                ELSE NOW()
            END
        ) 
        - TO_DAYS(
            CASE
                WHEN p.APPOINT_DATE <= '2015-01-01' THEN '2015-01-01'
                ELSE p.APPOINT_DATE
            END
        ) 
        + TO_DAYS('1600-01-01')
    )) - 1600
) AS WYears

,(
    SELECT EXTRACT(MONTH FROM FROM_DAYS(
        TO_DAYS(
            CASE 
                WHEN p.isExecutive = 1 THEN '2024-09-25'
                ELSE NOW()
            END
        ) 
        - TO_DAYS(
            CASE
                WHEN p.APPOINT_DATE <= '2015-01-01' THEN '2015-01-01'
                ELSE p.APPOINT_DATE
            END
        ) 
        + TO_DAYS('1600-01-01')
    )) - 1
) AS WMonths

,(
    SELECT EXTRACT(DAY FROM FROM_DAYS(
        TO_DAYS(
            CASE 
                WHEN p.isExecutive = 1 THEN '2024-09-25'
                ELSE NOW()
            END
        ) 
        - TO_DAYS(
            CASE
                WHEN p.APPOINT_DATE <= '2015-01-01' THEN '2015-01-01'
                ELSE p.APPOINT_DATE
            END
        ) 
        + TO_DAYS('1600-01-01')
    )) - 1
) AS WDays




            -- ,(SELECT EXTRACT(YEAR FROM FROM_DAYS(TO_DAYS(NOW()) - TO_DAYS(IF(p.`APPOINT_DATE`<='2015-01-01','2015-01-01',p.`APPOINT_DATE`)) + TO_DAYS(STR_TO_DATE('1600-01-01', '%Y-%m-%d')))) - 1600) AS WYears
            -- , (SELECT EXTRACT(MONTH FROM FROM_DAYS(TO_DAYS(NOW()) - TO_DAYS(IF(p.`APPOINT_DATE`<='2015-01-01','2015-01-01',p.`APPOINT_DATE`)) + TO_DAYS(STR_TO_DATE('1600-01-01', '%Y-%m-%d')))) - 1 ) AS WMonths
           -- , (SELECT EXTRACT(DAY FROM FROM_DAYS(TO_DAYS(NOW()) - TO_DAYS(IF(p.`APPOINT_DATE`<='2015-01-01','2015-01-01',p.`APPOINT_DATE`)) + TO_DAYS(STR_TO_DATE('1600-01-01', '%Y-%m-%d')))) - 1 ) AS WDays

            , CASE 
                WHEN p.IsExecutive = 1 THEN IFNULL(NewBasic_exec(p.`EMP_NO`, NOW()), 0)
                ELSE p.`NewBasicSalary`
            END AS BasicSalary

            ,pd.`PDName` AS Dept
            , d.`FullName` AS Sub_Dept
            ,cty.FullName AS City
             ,IFNULL(SUM(lr.`RequestAmount`),0)    AS LoanAmount
            ,(SELECT IFNULL(SUM(ld.`DeductionAmount`),0)   FROM `hr_employeeloandeduction` ld WHERE ld.`Emp_No` = p.`EMP_NO` AND ld.`LoanCode` = '008') AS GratuityLoanDeduction
            FROM `hr_employeepersonaldetail` p
            INNER JOIN hr_employeedepartmentdetails dp ON dp.`Emp_No` = p.`EMP_NO` AND dp.`ToDate` IS NULL
            INNER JOIN hr_subdepartment d ON d.`SDID` = dp.`DeptCode` 
            INNER JOIN hr_parentdepartment pd ON pd.`PDID`=d.`ParentID`
            INNER JOIN `hr_city` cty ON cty.Code = p.P_city_Code
            INNER JOIN `hr_employeetype` t ON t.`Code`=p.`EMPLOYEE_TYPE`
             LEFT JOIN `hr_employeeloanrequest` lr ON lr.`Emp_No` = p.`EMP_NO` AND lr.`Status` = 'A'  AND lr.`LoanCode` IN ('008','009')
            WHERE  p.`LEFT_DATE` IS NULL AND p.`EMP_STATUS`='A' AND p.`JobTypeId` = 1 AND p.`IsExecutive` = @exec  AND t.`FullName` IN ('Permanent Head Office', 'Permanent Zonal Employee') and p.IsTemperory=0";

            }




            else if (rdLeft.Checked)
            {
                sqlQuery = @"SELECT tblGR.*,(tblGR.GratuityLoan - tblGR.GratuityLoanDeduction) AS GratuityAmountBalance 
    ,(tblGR.GratuityAmount-(tblGR.GratuityLoan - tblGR.GratuityLoanDeduction)) AS NetGratuityAmountPayable FROM 
    (
    SELECT `Emp_no`,`Name`,`NIC_NO`,DATE(APPOINT_DATE) AS APPOINT_DATE, City,Dept
    ,GratuityApplicableDate,CONCAT(WYears,' Years, ',WMonths,' Months, ',WDays,' Days') AS WorkingYears
    ,BasicSalary
    ,CAST( (BasicSalary * IF(WMonths < 6, WYears, WYears + 1)) AS DECIMAL(18,2)) AS GratuityAmount
    ,IFNULL(LoanAmount,0) AS GratuityLoan
    ,GratuityLoanDeduction
    FROM (
    SELECT p.`EMP_NO`,p.`NAME`,p.`NIC_NO`
    ,p.`APPOINT_DATE`,DATE_FORMAT(p.LEFT_DATE, '%d-%b-%Y')  AS GratuityApplicableDate


   ,TIMESTAMPDIFF(YEAR, 
    IF(p.APPOINT_DATE <= '2015-01-01', '2015-01-01', p.APPOINT_DATE), 
    p.LEFT_DATE) AS WYears,
  TIMESTAMPDIFF(MONTH, 
    IF(p.APPOINT_DATE <= '2015-01-01', '2015-01-01', p.APPOINT_DATE) + 
    INTERVAL TIMESTAMPDIFF(YEAR, 
      IF(p.APPOINT_DATE <= '2015-01-01', '2015-01-01', p.APPOINT_DATE), 
      p.LEFT_DATE) YEAR, 
    p.LEFT_DATE) AS WMonths,
  TIMESTAMPDIFF(DAY, 
    IF(p.APPOINT_DATE <= '2015-01-01', '2015-01-01', p.APPOINT_DATE) + 
    INTERVAL TIMESTAMPDIFF(MONTH, 
      IF(p.APPOINT_DATE <= '2015-01-01', '2015-01-01', p.APPOINT_DATE), 
      p.LEFT_DATE) MONTH, 
    p.LEFT_DATE) AS WDays



    ,CASE 
        WHEN p.IsExecutive = 1 THEN IFNULL(NewBasic_exec(p.`EMP_NO`, NOW()), 0)
        ELSE p.`NewBasicSalary`
    END AS BasicSalary

    , IFNULL((SELECT CONCAT(city.ShortName,'-',hd.FullName) FROM hr_employeedepartmentdetails deptDet INNER JOIN hr_department hd ON deptDet.DeptCode = hd.Code INNER JOIN hr_city city ON hd.city_id = city.Code WHERE p.EMP_NO=deptDet.EMP_NO 
     ORDER BY deptDet.Created_Date DESC
    LIMIT 1),'NILL')  AS Dept
    ,cty.FullName AS City
     ,IFNULL(SUM(lr.`RequestAmount`),0)    AS LoanAmount
    ,(SELECT IFNULL(SUM(ld.`DeductionAmount`),0)   FROM `hr_employeeloandeduction` ld WHERE ld.`Emp_No` = p.`EMP_NO` AND ld.`LoanCode` = '008') AS GratuityLoanDeduction
    FROM `hr_employeepersonaldetail` p
    INNER JOIN `hr_city` cty ON cty.Code = p.P_city_Code
    INNER JOIN `hr_employeetype` t ON t.`Code`=p.`EMPLOYEE_TYPE`
     LEFT JOIN `hr_employeeloanrequest` lr ON lr.`Emp_No` = p.`EMP_NO` AND lr.`Status` = 'A'  AND lr.`LoanCode` IN ('008','009')
    WHERE  p.`LEFT_DATE` IS NOT NULL AND p.`LEFT_DATE` >= '2019-11-15'
    AND p.`JobTypeId` = 1 AND p.`IsExecutive` = @exec AND t.`FullName` IN ('Permanent Head Office', 'Permanent Zonal Employee') and  p.IsTemperory=0";
            }




            List<MySqlParameter> _params = new List<MySqlParameter>();
            using (var con = DAL.GetConnection())
            {
                _params.Add(new MySqlParameter("@exec", StateHelper.user_role == "023" ? "1" : "0"));


                if (ddlCity.SelectedValue.Trim() != "" && dept.Checked)
                {
                    sqlQuery += " AND p.`P_CITY_CODE` = @cityID";
                    _params.Add(new MySqlParameter("@cityID", ddlCity.SelectedValue.Trim()));
                }
                else if (ddlCity.SelectedValue.Trim() == "" && dept.Checked)
                {
                    sqlQuery += "  AND p.`P_CITY_CODE` in (SELECT city_code FROM `lcs_user_location` WHERE Userid = '" + StateHelper.userid + "')";
                }

                if (dept.Checked)
                {
                    if (!string.IsNullOrEmpty(ddlPdept.SelectedValue) && ddlPdept.SelectedValue != "0")
                    {
                        if (rdActive.Checked)
                        {
                            sqlQuery += " AND d.`ParentID` =  @pdid ";
                        }
                        _params.Add(new MySqlParameter("@pdid", ddlPdept.SelectedValue.Trim()));
                    }
                    if (!string.IsNullOrEmpty(ddlDepartments.SelectedValue))
                    {
                        if (ddlDepartments.SelectedValue.Trim() != "" && ddlDepartments.SelectedValue.Trim() != "All")
                        {
                            if (rdLeft.Checked)
                            {
                                sqlQuery += " AND d.`Code` =  @deptCode";
                            }
                            else
                            {
                                sqlQuery += " AND d.`SDID` =  @deptCode";

                            }
                            _params.Add(new MySqlParameter("@deptCode", ddlDepartments.SelectedValue.Trim()));
                        }
                    }
                }
                else if (emp.Checked)
                {
                    if (!string.IsNullOrEmpty(txtempdesc.Text.ToString()))
                    {
                        sqlQuery += " AND p.Emp_no = @empNo   ";
                        _params.Add(new MySqlParameter("@empNo", txtempcode.Text.ToString()));
                    }
                }

                if (!emp.Checked)
                {
                    sqlQuery += "GROUP BY p.`EMP_NO` ";
                }

                sqlQuery += ") AS xb WHERE xb.WYears > 0 ORDER BY NIC_NO ) AS tblGR;";

                var resultSet = DAL.ExecuteDataTable(con, CommandType.Text, sqlQuery, _params.ToArray());

                if (resultSet != null)
                {
                    if (resultSet.Rows.Count == 0)
                    {
                        throw new ArgumentException("No records found may be he is part time employee or Employee Duration is less than one year ");
                    }
                }
                else
                {
                    throw new ArgumentException("No records found");
                }

                if (ddlExport.SelectedValue != "1")
                {
                    ReportsClass rptClass = new ReportsClass(
                        resultSet,
                        @"Rpts\EmpGratuityReport.rpt",
                        "Gratuity Report",
                        "Leopards Courier Service Pvt. Ltd",
                        (Export)Convert.ToInt32(ddlExport.SelectedValue),
                        Response

                    );

                    if (dept.Checked)
                    {
                        criteria += (ddlCity.SelectedItem.Text.Trim()).ToNewLine();
                        if (ddlDepartments != null && ddlDepartments.SelectedItem != null)
                        {
                            criteria += (ddlDepartments.SelectedItem.Text.Trim()).ToNewLine();
                        }
                        else
                        {
                            criteria += "Department: Not Selected".ToNewLine();

                        }

                        rptClass.Criteria = criteria;
                    }
                    rptClass.PrintReport();
                }
                else
                {
                    resultSet.Columns["GratuityApplicableDate"].ColumnName = "LEFT_DATE";
                    resultSet.Columns["GratuityAmountBalance"].ColumnName = "Balance_Gratuity_Loan";
                    resultSet = LCS.SetColumnsOrder(resultSet, new string[] { "Emp_no", "Name", "NIC_NO", "APPOINT_DATE", "LEFT_DATE", "City", "Dept" });
                    LCS.ExportToExcel(resultSet, Response, "Gratuity Report", Context, "", "");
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
        Response.Redirect(Request.RawUrl, false);
        Context.ApplicationInstance.CompleteRequest();
    }
    protected void dept_CheckedChanged(object sender, EventArgs e)
    {
        lblReporttype.InnerText = "Department";
        btnUpload.Text = "Export Report";
        // ddlDepartments.SelectedValue = "00";
        ddlDepartments.Visible = true;
        txtempdesc.Visible = false;
        txtempcode.Visible = false;
        PdeptRow.Visible = true;
        rfvemp.Enabled = false;
        btnUpload.Enabled = StateHelper.user_role == "021" ? false : true;
        txtempdesc.Enabled = StateHelper.user_role == "021" ? false : true;
    }
    protected void emp_CheckedChanged(object sender, EventArgs e)
    {
        btnUpload.Text = "Export Report";
        lblReporttype.InnerText = "Employee";
        txtempdesc.Text = "";
        txtempcode.Text = "";
        ddlDepartments.Visible = false;
        txtempdesc.Visible = true;
        txtempcode.Visible = true;
        PdeptRow.Visible = false;
        //  rfvdept.Enabled = false;
        rfvemp.Enabled = true;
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
                    if (result[0].Split('~').Length == 2)
                    {
                        if (LCS.CheckEmployeeExistenceInactive(result[0].Split('~')[1], result[1]))
                        {
                            txtempdesc.Text = result[0].Split('~')[1];
                            txtempcode.Text = result[1];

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

            row[1] = "All";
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
        string sqlQuery = @"SELECT d.Code,d.fullname DeptName FROM hr_department d INNER JOIN hr_city c ON d.city_id=c.code where d.city_id in (" + StateHelper.usercities + ") and d.city_id=@cityID order by d.fullname asc";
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
    private void CleanUp()
    {
        txtempdesc.Clear();
        txtempcode.Clear();
        txtempdesc.Focus();
    }

    protected void ddlPdept_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindSubDept();
    }
}