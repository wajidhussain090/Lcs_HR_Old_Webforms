using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Globalization;
using System.Text;
using System.Web.Services;
using AjaxControlToolkit;

public partial class EmpLoanDet_rpt: Page
{


    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Employee Loan Details Report";
        DataRow dr = LCS.checkrights("004", "001", "004"); page_id = "004001004";
        if(dr != null)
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
        if(error)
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
        btnupdate.Enabled = false;
        btndelete.Enabled = false;
        if(StateHelper.Insert == "1")
        {
            btnUpload.Enabled = true;
        }
    }

    #endregion
    private void SetCalander()
    {
        DateTime startDate = new DateTime(StateHelper.workingdate.Year, 7, 1);
        DateTime endDate = new DateTime(StateHelper.workingdate.Year + 1, 7, 1).AddDays(-1);
        _requestDateFrom.StartDate = startDate;
        _requestDateFrom.EndDate = endDate;
        _requestDateTo.StartDate = startDate;
        _requestDateTo.EndDate = endDate;
    }
    protected void Page_Load(object sender, EventArgs e)
    {


        if(Session["userid"] != null)
        {
            pnlmessage.Visible = false;
            try
            {
                if(!IsPostBack)
                {

                    GetData();
                    buttonscheck();
                    SetCalander();

                }
                else
                {

                    if(Request[txtRequestDateFrom.UniqueID] != null)
                    {
                        if(Request[txtRequestDateFrom.UniqueID].Length > 0)
                        {
                            txtRequestDateFrom.Text = Request[txtRequestDateFrom.UniqueID];
                            _requestDateFrom.SelectedDate = DateTime.Parse(Request[txtRequestDateFrom.UniqueID], new CultureInfo("EN-GB"), DateTimeStyles.AssumeLocal);
                        }
                    }

                    if(Request[txtRequestDateTo.UniqueID] != null)
                    {
                        if(Request[txtRequestDateTo.UniqueID].Length > 0)
                        {
                            txtRequestDateTo.Text = Request[txtRequestDateTo.UniqueID];
                            _requestDateTo.SelectedDate = DateTime.Parse(Request[txtRequestDateTo.UniqueID], new CultureInfo("EN-GB"), DateTimeStyles.AssumeLocal);
                        }
                    }
                }

            }
            catch(ArgumentException ex)
            {

                message(ex.Message, true);
            }
            catch(MySqlException ex)
            {
                ErrorLogger.LogError(ex);
                message("Database Error", true);
            }
            catch(Exception ex)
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
        _requestDateFrom.SelectedDate = StateHelper.workingdate;
        _requestDateTo.SelectedDate = StateHelper.workingdate;
        cbRequestDate.Checked = false;
        txtRequestDateFrom.Enabled = false;
        txtRequestDateTo.Enabled = false;

        cbEmpID.Checked = false;
        txtEmployeeDescription.Enabled = false;

        txtLoanDescription.Enabled = false;



    }


    private bool CheckEmpExists(MySqlConnection con)
    {
        bool flag = false;

        var isEmployeeExists = LCS.Exists(new List<Tuple<string, string>>(){       
            Tuple.Create<string,string>("hr_employeepersonaldetail","Emp_No=@Emp_No")            
            }, con, new MySqlParameter[] { new MySqlParameter("@Emp_No", txtEmployeeCode.Text.Trim())           
            });

        if(isEmployeeExists.Tables[0].Rows[0][0].ToString().Equals("0", StringComparison.OrdinalIgnoreCase))
        {

            flag = false;
            throw new ArgumentException("Employee does not exists in database!");
        }
        else
        {
            flag = true;
        }


        return flag;
    }
    private bool CheckEmpExists(string empName, string emp_No)
    {
        bool flag = false;

        using(var con = DAL.GetConnection())
        {
            var isEmployeeExists = LCS.Exists(new List<Tuple<string, string>>(){       
            Tuple.Create<string,string>("hr_employeepersonaldetail","Emp_No=@Emp_No and NAME=@NAME")            
            }, con, new MySqlParameter[] { new MySqlParameter("@Emp_No", emp_No) ,new MySqlParameter("@NAME",empName)          
            });

            if(isEmployeeExists.Tables[0].Rows[0][0].ToString().Equals("0", StringComparison.OrdinalIgnoreCase))
            {

                flag = false;
                throw new ArgumentException("Employee does not exists in database!");
            }
            else
            {
                flag = true;
            }
        }


        return flag;
    }
    private bool CheckLoanExists(MySqlConnection con)
    {
        bool flag = false;

        var isEmployeeExists = LCS.Exists(new List<Tuple<string, string>>(){       
            Tuple.Create<string,string>("hr_employeeloanrequest","LR_No=@LR_No")            
            }, con, new MySqlParameter[] { new MySqlParameter("@LR_No", txtLoanRequestID.Text.Trim())           
            });

        if(isEmployeeExists.Tables[0].Rows[0][0].ToString().Equals("0", StringComparison.OrdinalIgnoreCase))
        {

            flag = false;
            throw new ArgumentException("Loan Request does not exists in database!");
        }
        else
        {
            flag = true;
        }


        return flag;
    }
    private bool CheckLoanExists(string loanRequestID)
    {
        bool flag = false;

        using(var con = DAL.GetConnection())
        {
            var isEmployeeExists = LCS.Exists(new List<Tuple<string, string>>(){       
            Tuple.Create<string,string>("hr_employeeloanrequest","LR_No=@LR_No")            
            }, con, new MySqlParameter[] { new MySqlParameter("@LR_No", loanRequestID)           
            });

            if(isEmployeeExists.Tables[0].Rows[0][0].ToString().Equals("0", StringComparison.OrdinalIgnoreCase))
            {

                flag = false;
                throw new ArgumentException("Loan Request does not exists in database!");
            }
            else
            {
                flag = true;
            }


        }
        return flag;
    }
    protected void btnsave_Click(object sender, EventArgs e)
    {
        try
        {

            string criteria = "''";
            StringBuilder sqlQuery = new StringBuilder();
            StringBuilder loanQuery = new StringBuilder();
            StringBuilder Query_Parameter = new StringBuilder();
            StringBuilder Query_GroupBY = new StringBuilder();
            StringBuilder Query_OrderBY = new StringBuilder();

            #region Old_Query
            //if (ddlReportType.SelectedIndex == 0)
            //{
            //    loanQuery.Append(@"
            //                        SELECT
            //                        z.FullName AS Zone,
            //                        c.FullName AS City,
            //                        req.Emp_no,
            //                        per.Name,
            //                        IFNULL((SELECT hd.FullName FROM hr_employeedepartmentdetails deptDet INNER JOIN hr_department hd ON deptDet.DeptCode = hd.Code INNER JOIN hr_city city ON hd.city_id = city.Code WHERE per.EMP_NO=deptDet.EMP_NO 
            //                        ORDER BY deptDet.Created_Date DESC
            //                        LIMIT 1),'NILL')  AS Dept,
            //                        IFNULL((SELECT j.FullName FROM hr_employeejobdetails jd INNER JOIN hr_jobs j ON jd.jobCode = j.Code  WHERE per.EMP_NO=jd.EMP_NO 
            //                        ORDER BY jd.Created_Date DESC
            //                        LIMIT 1),'NILL')  AS Desig,
            //                        Lntype.FullName Loan_Type,
            //                        DATE(lnDisb.DisbursedDate) AS DisbursedDate,
            //                        lnDisb.DisbursedAmount,
            //                        req.RequestInstallments AS TotalInstallments,
            //                        lnDisb.DeductionStartDate,
            //                        lnDisb.DeductionInstallments,
            //                        lnDeduc.DeductionDate,
            //                        0 AS Deducted_from_Salary_of_June,
            //                        lnDeduc.DeductionAmount,
            //                        lnDeduc.Balance,
            //                        req.Reason
            //                        /*req.LR_No,
            //                        lnDisb.LD_No,
            //                        lnDeduc.LDed_No,
            //                        req.RequestDate,
            //                        req.RequestAmount
            //                        */
            //                        FROM hr_employeeloanrequest req 
            //                         LEFT JOIN hr_employeepersonaldetail per ON req.emp_no = per.emp_no
            //                         INNER JOIN lcs_user_location lul ON lul.city_code= per.P_CITY_CODE
            //                         INNER JOIN hr_loantypes Lntype  ON req.LoanCode = Lntype.Code
            //                         INNER JOIN hr_employeeloandisbursed lnDisb ON req.LR_No = lnDisb.LR_No
            //                         INNER JOIN hr_employeeloandeduction lnDeduc ON lnDisb.LD_No = lnDeduc.LD_No
            //                         INNER JOIN hr_city c ON c.Code = per.P_CITY_CODE
            //                         INNER JOIN hr_regionalzones z ON z.Code =c.RZoneCode
            //                        WHERE req.Status = 'A' AND per.EMP_STATUS <> 'I' AND lul.userid='" + StateHelper.userid+"'");
            //}
            //else
            //{
            //    loanQuery.Append(@" SELECT
            //                            z.FullName AS Zone,
            //                            c.FullName AS City,
            //                            req.Emp_no,
            //                            per.Name,
            //                            IFNULL((SELECT hd.FullName FROM hr_employeedepartmentdetails deptDet INNER JOIN hr_department hd ON deptDet.DeptCode = hd.Code INNER JOIN hr_city city ON hd.city_id = city.Code WHERE per.EMP_NO=deptDet.EMP_NO 
            //                            ORDER BY deptDet.Created_Date DESC
            //                            LIMIT 1),'NILL')  AS Dept,
            //                            IFNULL((SELECT j.FullName FROM hr_employeejobdetails jd INNER JOIN hr_jobs j ON jd.jobCode = j.Code  WHERE per.EMP_NO=jd.EMP_NO 
            //                            ORDER BY jd.Created_Date DESC
            //                            LIMIT 1),'NILL')  AS Desig,
            //                            Lntype.FullName Loan_Type,
            //                            DATE(lnDisb.DisbursedDate) AS DisbursedDate,
            //                            lnDisb.DisbursedAmount,
            //                            req.RequestInstallments AS TotalInstallments,
            //                            lnDisb.DeductionStartDate,
            //                            lnDisb.DeductionInstallments,
            //                            lnDeduc.DeductionDate,
            //                            0 AS Deducted_from_Salary_of_June,
            //                            lnDeduc.DeductionAmount,
            //                            lnDeduc.Balance,
            //                            req.Reason
            //                            /*req.LR_No,
            //                            lnDisb.LD_No,
            //                            lnDeduc.LDed_No,
            //                            req.RequestDate,
            //                            req.RequestAmount
            //                            */
            //                            FROM hr_employeeloanrequest req 
            //                             LEFT JOIN hr_employeepersonaldetail per ON req.emp_no = per.emp_no
            //                             INNER JOIN lcs_user_location lul ON lul.city_code= per.P_CITY_CODE
            //                             INNER JOIN hr_loantypes Lntype  ON req.LoanCode = Lntype.Code
            //                             INNER JOIN hr_employeeloandisbursed lnDisb ON req.LR_No = lnDisb.LR_No
            //                             INNER JOIN hr_employeeloandeduction lnDeduc ON lnDisb.LD_No = lnDeduc.LD_No
            //                             INNER JOIN hr_city c ON c.Code = per.P_CITY_CODE
            //                             INNER JOIN hr_regionalzones z ON z.Code =c.RZoneCode
            //                            WHERE
            //                                req.Status = 'A'
            //                                    AND per.EMP_STATUS <> 'I' AND lul.userid='" + StateHelper.userid+"' ");
            //}
            #endregion
            if (ddlReportType.SelectedValue != "0")
            {
                loanQuery.Append(@" SELECT Fintab.* FROM 
                    ( SELECT 
                    z.FullName AS Zone,
                    c.FullName AS City,
                    lnDed.Emp_No,  
                    req.LR_No, 
                    req.LoanCode,
                    GetRouteCodeWithName(lnDed.Emp_No) NAME,
                    j.FullName AS Designation, 
                    GetEmpDepartmentName(lnDed.Emp_No,NOW())Department,  
                    lnTyp.FullName TYPE,
                    DATE(lnDis.DisbursedDate) AS DisbursedDate,
                    lnDis.DisbursedAmount,
                    req.RequestInstallments AS TotalInstallments,
                    (SELECT COUNT(*) FROM  hr_employeeloandeduction eld 
                    			WHERE eld.emp_No = lnDed.Emp_No 
                    			 AND eld.LD_NO = lnDed.LD_NO 
                    			AND eld.LoanCode = lnDed.LoanCode
                    			AND eld.DeductionDate <= lnDed.DeductionDate 
                    			)	AS DeductionInstallments,
                    lnDis.DeductionStartDate,
                    DATE_ADD(lnDis.DeductionStartDate, INTERVAL req.RequestInstallments MONTH) AS ENDDATE, 
                    lnDed.DeductionDate,
                    MONTHNAME(lnDed.DeductionDate) AS Salary_Month,
                    SUM(lnDed.DeductionAmount) AS DeductionAmount,
                    MIN(lnDed.Balance) AS  loan_balance,
                    req.RequestAmount,
                    req.Reason
                      FROM hr_employeeloandeduction lnDed
                      INNER JOIN hr_employeeloandisbursed lnDis ON lnDed.LD_No = lnDis.LD_No
								AND lnDed.Emp_No = lnDis.Emp_No
                      INNER JOIN hr_loantypes lnTyp ON lnDed.LoanCode = lnTyp.Code
								AND lnDis.LoanCode = lnTyp.Code
                      INNER JOIN hr_employeepersonaldetail perDet ON lnDed.Emp_No = perDet.EMP_NO
                      INNER JOIN hr_employeejobdetails ej ON ej.Emp_No = perDet.EMP_NO
								AND ej.EffectiveTo IS NULL
                      INNER JOIN hr_Jobs J ON J.Code = ej.JobCode
                      INNER JOIN hr_employeeloanrequest req ON req.Emp_No = lnDed.Emp_No
								AND req.LR_No = lnDis.LR_No
                      INNER JOIN hr_city c ON c.Code = perDet.P_CITY_CODE
                      INNER JOIN hr_regionalzones z ON z.Code =c.RZoneCode 
                      WHERE req.Status = 'A' AND perDet.EMP_STATUS <> 'I' AND lntyp.`Code` <> '009' {0} {1}");

                loanQuery.Append(@" Union ALL SELECT 
                    z.FullName AS Zone,
                    c.FullName AS City,
                    lnDed.Emp_No,  
                    req.LR_No, 
                    req.LoanCode,
                    GetRouteCodeWithName(lnDed.Emp_No) NAME,
                    j.FullName AS Designation, 
                    GetEmpDepartmentName(lnDed.Emp_No,NOW())Department,  
                    lnTyp.FullName TYPE,
                    DATE(lnDis.DisbursedDate) AS DisbursedDate,
                    lnDis.DisbursedAmount,
                    req.RequestInstallments AS TotalInstallments,
                    IFNULL((SELECT COUNT(*) FROM  hr_employeeloandeduction eld 
                    			WHERE eld.emp_No = lnDed.Emp_No 
                    			 AND eld.LD_NO = lnDed.LD_NO 
                    			AND eld.LoanCode = lnDed.LoanCode
                    			AND eld.DeductionDate <= lnDed.DeductionDate 
                    			),0)	AS DeductionInstallments,
                    lnDis.DeductionStartDate,
                    DATE_ADD(lnDis.DeductionStartDate, INTERVAL req.RequestInstallments MONTH) AS ENDDATE, 
                    lnDed.DeductionDate,
                    MONTHNAME(lnDed.DeductionDate) AS Salary_Month,
                    SUM(lnDed.DeductionAmount) AS DeductionAmount,
                    MIN(lnDed.Balance) AS  loan_balance,
                    req.RequestAmount,
                    req.Reason
                      FROM hr_employeeloanrequest req           
                      INNER JOIN hr_employeepersonaldetail perDet ON  perDet.EMP_NO = req.`Emp_No`
									AND req.`LoanCode` = '009'
                      INNER JOIN hr_employeejobdetails ej ON ej.Emp_No = perDet.EMP_NO
								AND ej.EffectiveTo IS NULL
                      INNER JOIN hr_Jobs J ON J.Code = ej.JobCode
                      INNER JOIN hr_city c ON c.Code = perDet.P_CITY_CODE
                      INNER JOIN hr_regionalzones z ON z.Code =c.RZoneCode           
                      LEFT JOIN hr_employeeloandisbursed lnDis ON lnDis.`LR_No` = req.`LR_No`
								AND lnDis.Emp_No = req.`Emp_No`
							--	AND req.`LR_No` = '0000008598'
			LEFT JOIN hr_employeeloandeduction lnDed ON  lnDed.Emp_No = req.Emp_No 
								AND lnded.`LD_No` = lndis.`LD_No`						
                      LEFT JOIN hr_loantypes lnTyp ON lnDed.LoanCode = lnTyp.Code
								AND lnDis.LoanCode = lnTyp.Code
                      
                      WHERE req.Status = 'A' AND perDet.EMP_STATUS <> 'I'  {0} {1} {2}");
            }
            else
            {
                loanQuery .Append(@"SELECT
  Fintab.*
FROM
  (SELECT
    z.FullName AS Zone,
    c.FullName AS City,
    lnDed.Emp_No,
    req.LR_No,
    req.LoanCode,
    GetRouteCodeWithName (lnDed.Emp_No) NAME,
    j.FullName AS Designation,
    GetEmpDepartmentName (lnDed.Emp_No, NOW()) Department,
    lnTyp.FullName TYPE,
    DATE(lnDis.DisbursedDate) AS DisbursedDate,
    lnDis.DisbursedAmount,
   -- (lnDed.DeductionAmount) DeductionAmount,
    req.RequestInstallments AS TotalInstallments,
    (SELECT
      COUNT(*)
    FROM
      hr_employeeloandeduction eld
    WHERE eld.emp_No = lnDed.Emp_No
      AND eld.LD_NO = lnDed.LD_NO
      AND eld.LoanCode = lnDed.LoanCode
      AND eld.DeductionDate <= lnDed.DeductionDate) AS DeductionInstallments,
    lnDis.DeductionStartDate,
    DATE_ADD(
      lnDis.DeductionStartDate,
      INTERVAL req.RequestInstallments MONTH
    ) AS ENDDATE,
    lnDed.DeductionDate,
    MONTHNAME(lnDed.DeductionDate) AS Salary_Month,
    lnDed.DeductionAmount,
    lnDed.Balance AS loan_balance,
    req.RequestAmount,
    req.Reason
  FROM
    hr_employeeloandeduction lnDed
    INNER JOIN hr_employeeloandisbursed lnDis
      ON lnDed.LD_No = lnDis.LD_No
      AND lnDed.Emp_No = lnDis.Emp_No
    INNER JOIN hr_loantypes lnTyp
      ON lnDed.LoanCode = lnTyp.Code
      AND lnDis.LoanCode = lnTyp.Code
      AND lntyp.code <> '009'
    INNER JOIN hr_employeepersonaldetail perDet
      ON lnDed.Emp_No = perDet.EMP_NO
    INNER JOIN hr_employeejobdetails ej
      ON ej.Emp_No = perDet.EMP_NO
      AND ej.EffectiveTo IS NULL
    INNER JOIN hr_Jobs J
      ON J.Code = ej.JobCode
    INNER JOIN hr_employeeloanrequest req
      ON req.Emp_No = lnDed.Emp_No
      AND req.LR_No = lnDis.LR_No
    INNER JOIN hr_city c
      ON c.Code = perDet.P_CITY_CODE
    INNER JOIN hr_regionalzones z
      ON z.Code = c.RZoneCode
  WHERE req.Status = 'A'
    AND perDet.EMP_STATUS <> 'I' {0}
  UNION
  ALL
  SELECT
    z.FullName AS Zone,
    c.FullName AS City,
    lnDed.Emp_No,
    req.LR_No,
    req.LoanCode,
    GetRouteCodeWithName (lnDed.Emp_No) NAME,
    j.FullName AS Designation,
    GetEmpDepartmentName (lnDed.Emp_No, NOW()) Department,
    lnTyp.FullName TYPE,
    DATE(lnDis.DisbursedDate) AS DisbursedDate,
    lnDis.DisbursedAmount,
  --  (lnDed.DeductionAmount) DeductionAmount,
    req.RequestInstallments AS TotalInstallments,
    (SELECT
      COUNT(*)
    FROM
      hr_employeeloandeduction eld
    WHERE eld.emp_No = lnDed.Emp_No
      AND eld.LD_NO = lnDed.LD_NO
      AND eld.LoanCode = lnDed.LoanCode
      AND eld.DeductionDate <= lnDed.DeductionDate) AS DeductionInstallments,
    lnDis.DeductionStartDate,
    DATE_ADD(
      lnDis.DeductionStartDate,
      INTERVAL req.RequestInstallments MONTH
    ) AS ENDDATE,
    lnDed.DeductionDate,
    MONTHNAME(lnDed.DeductionDate) AS Salary_Month,
    lnDed.DeductionAmount,
    lnDed.Balance AS loan_balance,
    req.RequestAmount,
    req.Reason
  FROM hr_employeeloanrequest req           
                      INNER JOIN hr_employeepersonaldetail perDet ON  perDet.EMP_NO = req.`Emp_No`
									AND req.`LoanCode` = '009'
                      INNER JOIN hr_employeejobdetails ej ON ej.Emp_No = perDet.EMP_NO
								AND ej.EffectiveTo IS NULL
                      INNER JOIN hr_Jobs J ON J.Code = ej.JobCode
                      INNER JOIN hr_city c ON c.Code = perDet.P_CITY_CODE
                      INNER JOIN hr_regionalzones z ON z.Code =c.RZoneCode           
                      LEFT JOIN hr_employeeloandisbursed lnDis ON lnDis.`LR_No` = req.`LR_No`
								AND lnDis.Emp_No = req.`Emp_No`
							--	AND req.`LR_No` = '0000008598'
			LEFT JOIN hr_employeeloandeduction lnDed ON  lnDed.Emp_No = req.Emp_No 
								AND lnded.`LD_No` = lndis.`LD_No`						
                      LEFT JOIN hr_loantypes lnTyp ON lnDed.LoanCode = lnTyp.Code
								AND lnDis.LoanCode = lnTyp.Code
                      
                      WHERE req.Status = 'A' AND perDet.EMP_STATUS <> 'I' {0} {2}");
            }

            List<MySqlParameter> _parameters = new List<MySqlParameter>();
            DataSet _fetchedData = null;
            using(var con = DAL.GetConnection())
            {
                if(cbEmpID.Checked)
                {
                    if(!string.IsNullOrEmpty(txtEmployeeCode.Text.Trim()))
                    {
                        var isExists = CheckEmpExists(con);
                        if(isExists)
                        {

                            if(ddlReportType.SelectedIndex == 0)
                            {
                                Query_Parameter.Append(" and req.Emp_No=@EMP_NO");
                            }
                            else
                            {
                                Query_Parameter.Append(" and req.Emp_No=@Emp_No");
                            }

                            _parameters.Add(new MySqlParameter("@EMP_NO", txtEmployeeCode.Text.Trim()));
                            criteria += string.Format("Emp # : \"{0}\"", txtEmployeeCode.Text.Trim()).ToNewLine();

                        }
                    }
                    else
                    {
                        txtEmployeeDescription.Focus();
                        throw new ArgumentException("Select an employee first.");
                    }
                }
                if(cbLoanRequest.Checked)
                {
                    if(!string.IsNullOrEmpty(txtLoanRequestID.Text.Trim()))
                    {
                        var isExists = CheckLoanExists(con);
                        if(isExists)
                        {

                            if(ddlReportType.SelectedIndex == 0)
                            {
                                Query_Parameter.Append(" and req.LR_No=@LR_No");
                            }
                            else
                            {
                                Query_Parameter.Append(" and req.LR_No=@LR_No");
                            }
                            _parameters.Add(new MySqlParameter("@LR_No", txtLoanRequestID.Text.Trim()));
                            criteria += string.Format("Request # : \"{0}\"", txtLoanRequestID.Text.Trim()).ToNewLine();
                        }
                    }
                    else
                    {
                        txtLoanDescription.Focus();
                        throw new ArgumentException("Select an Loan Request first.");
                    }
                }

                if(cbRequestDate.Checked)
                {

                    if(_requestDateFrom.SelectedDate > _requestDateTo.SelectedDate)
                    {
                        txtRequestDateFrom.Focus();
                        throw new ArgumentException("From date should be smaller than To date.");
                    }

                    Query_Parameter.Append(" and req.RequestDate between @fromDate and @toDate");
                    _parameters.Add(new MySqlParameter("@fromDate", _requestDateFrom.SelectedDate));
                    _parameters.Add(new MySqlParameter("@toDate", _requestDateTo.SelectedDate));

                    criteria += string.Format("Request Date From \"{0}\" To \"{1}\"", _requestDateFrom.SelectedDate.Value.ToString("dd-MMM-yyyy"), _requestDateTo.SelectedDate.Value.ToString("dd-MMM-yyyy")).ToNewLine();

                }
                if (ddlZone.SelectedValue != "00" && ddlZone.SelectedValue != "")
                {
                    Query_Parameter.Append(" AND z.Code = @Zone");
                    _parameters.Add(new MySqlParameter("@Zone", ddlZone.SelectedValue.ToString()));
                }
                if (ddlCity.SelectedValue != "00" && ddlCity.SelectedValue != "")
                {
                    Query_Parameter.Append(" AND c.Code = @City");

                    _parameters.Add(new MySqlParameter("@City", ddlZone.SelectedValue.ToString()));
                }
                //if(ddlReportType.SelectedIndex == 0)
                //    deductionQuery.Append(";");
                sqlQuery.Append(loanQuery.ToString());
                if (ddlReportType.SelectedValue != "0")
                {
                    Query_GroupBY.Append(@" GROUP BY req.Emp_No, req.LR_No, lndis.LD_No, req.LoanCode");
                }
                Query_OrderBY.Append(" )Fintab ORDER BY Fintab.emp_no, Fintab.LR_No, Fintab.LoanCode");

                _fetchedData = DAL.ExecuteDataset(con, CommandType.Text, string.Format(sqlQuery.ToString(),Query_Parameter.ToString(), Query_GroupBY.ToString(), Query_OrderBY.ToString()), _parameters.ToArray());

            }
            if(_fetchedData.Tables[0].Rows.Count == 0)
            {
                throw new ArgumentException("No data found.");
            }

            ReportsClass rptClass = null;
            if (ddlExport.SelectedValue=="0")
            {

            
            if(ddlReportType.SelectedIndex == 0)
            {
                rptClass = new ReportsClass(
         _fetchedData.Tables[0].Copy(),
         @"Rpts\EmpLnDet_New.rpt",
         "Employee Loan (Detail Report)",
         "Leopards Courier Service Pvt. Ltd",
         (Export)ddlExport.SelectedIndex,
         Response
         );
            }
            else
            {
                rptClass = new ReportsClass(
                        _fetchedData.Tables[0].Copy(),
                        @"Rpts\empLoan_Summary_New.rpt",
                        "Employee Loan (Summary Report)",
                        "Leopards Courier Service Pvt. Ltd",
                        (Export)ddlExport.SelectedIndex,
                        Response
                        );
            }

            if(cbEmpID.Checked)
            {
                /* Supressing controls */
                //rptClass.SuppressedControls.Add("lblReportCriteria");
                //rptClass.SuppressedControls.Add("txtCriterial");
                //rptClass.SuppressedControls.Add("lblCriterialColon");

            }
            else
            {
                criteria += "Employees : All".ToNewLine();
            }

            rptClass.Criteria = criteria;
            rptClass.PrintReport();
            }
            else
            {
                LCS.ExportToExcel(_fetchedData.Tables[0], Response, "Loan Detail Report", Context, "", "Loan_Detail_Report");
            }
        }
        catch(ArgumentException ex)
        {

            message(ex.Message, true);
        }
        catch(Exception ex)
        {
            ErrorLogger.LogError(ex);
            message("Error Occurred ", true);
        }

    }


    protected void btnreset_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.RawUrl, false);
        Context.ApplicationInstance.CompleteRequest();

    }


    protected void ddlReportType_SelectedIndexChanged(object sender, EventArgs e)
    {
        if(ddlReportType.SelectedIndex != 0)
        {
            txtEmployeeCode.Text = "";
            txtEmployeeDescription.Text = "";
            cbEmpID.Checked = false;
        }
    }



    [WebMethod(true)]
    public static List<string> GetLoanRequests(string prefixText, int count)
    {
        using(var con = DAL.GetConnection())
        {
            using(MySqlCommand cmd = new MySqlCommand())
            {
                cmd.CommandText = @"SELECT concat( per.NAME,'|',req.LR_No) Result 
                FROM  hr_employeeloanrequest req
    left join hr_employeepersonaldetail per
    on req.Emp_No=per.EMP_NO
INNER JOIN lcs_user_location lul ON lul.city_code= per.P_CITY_CODE
    inner join hr_loantypes Lntype on req.LoanCode=Lntype.Code " +
                "WHERE req.Status = 'A' and per.EMP_STATUS='A' AND lul.userid='"+StateHelper.userid+"' and (per.NAME LIKE '" + prefixText + "%' OR req.LR_No LIKE '" + prefixText + "%') limit " + count + "";
                cmd.Connection = con;

                List<string> requestList = new List<string>();
                using(MySqlDataReader sdr = cmd.ExecuteReader())
                {
                    while(sdr.Read())
                    {
                        requestList.Add(sdr["Result"].ToString());
                    }
                }
                con.Close();
                return requestList;
            }
        }
    }
    [WebMethod(true)]
    public static string LoanExists(string description, string id)
    {
        string sqlQuery = @"select if(exists(select 1 from
hr_employeeloanrequest req
    left join hr_employeepersonaldetail per
    on req.Emp_No=per.EMP_NO
    inner join hr_loantypes Lntype on req.LoanCode=Lntype.Code
where 
req.Status = 'A' and per.EMP_STATUS='A'
    and req.LR_No=@LR_No and per.NAME=@NAME),1,0);";
        using(var con = DAL.GetConnection())
        {
            var isLoanExists = DAL.ExecuteScalar(con, System.Data.CommandType.Text, sqlQuery
                 , new MySqlParameter("@LR_No", id.Trim())
                , new MySqlParameter("@NAME", description.Trim())
                );
            if(isLoanExists != null || !Convert.IsDBNull(isLoanExists))
            {
                return isLoanExists.ToString();
            }
        }

        return "0";
    }
    protected void cbEmpID_CheckedChanged(object sender, EventArgs e)
    {

        rfvTxtEmployeeCode.Enabled = cbEmpID.Checked;
        txtEmployeeDescription.Enabled = cbEmpID.Checked;

    }
    protected void cbLoanRequest_CheckedChanged(object sender, EventArgs e)
    {

        rfvLoanRequest.Enabled = cbLoanRequest.Checked;
        txtLoanDescription.Enabled = cbLoanRequest.Checked;

    }
    protected void cbRequestDate_CheckedChanged(object sender, EventArgs e)
    {

        // rfvDateFrom.Enabled = cbRequestDate.Checked;
        txtRequestDateFrom.Enabled = cbRequestDate.Checked;
        //rfvToDate.Enabled = cbRequestDate.Checked;
        txtRequestDateTo.Enabled = cbRequestDate.Checked;

    }
    protected void txtEmployeeDescription_TextChanged(object sender, EventArgs e)
    {
        try
        {
            string[] result = LCS.SplitString(txtEmployeeDescription.Text.Trim());
            if(result != null)
            {
                if(result.Length == 2)
                {


                    if(result[0].Split('~').Count() == 2)
                    {
                        if(LCS.CheckEmployeeExistence(result[0].Split('~')[1], result[1]))
                    {
                            txtEmployeeDescription.Text = result[0].Split('~')[1];
                        txtEmployeeCode.Text = result[1];

                        }
                        else
                        {
                            txtEmployeeDescription.Clear();
                            txtEmployeeCode.Clear();
                            txtEmployeeDescription.Focus();
                        }
                    }
                    else
                    {
                        txtEmployeeDescription.Clear();
                        txtEmployeeCode.Clear();
                        txtEmployeeDescription.Focus();
                    }
                }
                else
                {
                    txtEmployeeDescription.Clear();
                    txtEmployeeCode.Clear();
                    txtEmployeeDescription.Focus();
                }
            }
            else
            {
                txtEmployeeDescription.Clear();
                txtEmployeeCode.Clear();
                txtEmployeeDescription.Focus();
            }
        }
        catch
        {
            txtEmployeeDescription.Clear();
            txtEmployeeCode.Clear();
            txtEmployeeDescription.Focus();
        }
        
    }
    protected void txtLoanDescription_TextChanged(object sender, EventArgs e)
    {
        try
        {
            var splitedText = txtLoanDescription.Text.Trim().Split('|');
            if(splitedText.Length == 2)
            {
                var id = splitedText[1];
                if(CheckLoanExists(id))
                {
                    txtLoanRequestID.Text = splitedText[1];
                    txtLoanDescription.Text = splitedText[0];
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
        catch(ArgumentException ex)
        {
            CleanUp();
            message(ex.Message, true);
            
            

        }
        catch(Exception ex)
        {
            CleanUp();
            ErrorLogger.LogError(ex);
            message("Unknown error occurred", true);
        }
    }
    private void CleanUp()
    {
        txtLoanRequestID.Clear();
        txtLoanDescription.Clear();
        txtLoanDescription.Focus();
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
}