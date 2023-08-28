using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Text;



public partial class SalaryTracking: System.Web.UI.Page
{



    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");

        title.Text = "Salary Tracking";


        DataRow dr = LCS.checkrights("004", "002", "005"); page_id = "004002005";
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


    #endregion
    protected void Page_Load(object sender, EventArgs e)
    {

        if(Session["userid"] != null)
        {
            pnlmessage.Visible = false;
            try
            {

                if(!IsPostBack)
                {
                    getdata();
                }
                else
                {

                    if(Request[txtEmployeeCode.UniqueID].Length > 0)
                    {
                        txtEmployeeCode.Text = Request[txtEmployeeCode.UniqueID];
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

    protected void getdata()
    {
        var workingDate = StateHelper.workingdate;
        txtEmployeeDescription.Enabled = true;
        



    }

    protected void btnreset_Click(object sender, EventArgs e)
    {

        Response.Redirect(Request.RawUrl, false);
        Context.ApplicationInstance.CompleteRequest();
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        try
        {
            bool employeeSelected = false;
            
            StringBuilder sqlQuery = new StringBuilder();
            sqlQuery.Append(@"   
SELECT he.EMP_NO,he.NAME,he.F_NAME,he.EMP_STATUS,he.dual_job_approve,he.generate_salary ,he.IsExecutive FROM hr_employeepersonaldetail he WHERE he.EMP_NO=@emp_no;
SELECT hd.FullName Department,DATE_FORMAT(he.FromDate,'%d/%m/%Y') FromDate,DATE_FORMAT(he.ToDate,'%d/%m/%Y')ToDate  FROM hr_employeedepartmentdetails he INNER JOIN hr_subdepartment hd ON he.DeptCode = hd.`SDID` WHERE he.Emp_No=@emp_no;
SELECT hs.Name shift,DATE_FORMAT( he.FromDate,'%d/%m/%Y')FromDate,DATE_FORMAT(he.ToDate,'%d/%m/%Y' )ToDate FROM hr_employeeshifttimings he INNER JOIN hr_shiftdetails hs ON he.ShiftCode = hs.Code WHERE he.Emp_No=@emp_no;
/*SELECT he.SalaryAmount, DATE_FORMAT( he.EffectiveFrom,'%d/%m/%Y')EffectiveFrom, DATE_FORMAT(he.EffectiveTo,'%d/%m/%Y' )EffectiveTo, he.IncrementAmount, he.Current_Flag, he.AmtCash  FROM hr_employeesalarydetails he WHERE he.Emp_No=@emp_no;*/
/*SELECT he.Year, he.Month, he.Absents, he.ruleAbsents, he.adjustmentAbsent, he.adjustmentRAbsent  FROM hr_employeeattendanceprocess he WHERE he.emp_no=@emp_no ORDER BY he.Year desc,he.Month DESC LIMIT 3;*/
/*SELECT *,IFNULL(CONVERT(hss.Created_Date,char),'N/A') payslip   FROM hr_salaryprocessed_hdr hsh LEFT JOIN hr_salaryvouchers_status hss ON hsh.SalaryYear = hss.year AND hsh.SalaryMonth = hss.month AND hsh.Emp_No = hss.emp_no WHERE hsh.Emp_No=@emp_no ORDER BY hsh.SalaryYear Desc,hsh.SalaryMonth DESC LIMIT 12;*/
SELECT 

DATE_FORMAT(CONCAT(hsh.SalaryYear,'-',hsh.SalaryMonth,'-','01'),'%b-%Y') AS MonthYear
,DATE_FORMAT(hsh.SalaryProcessedDate,'%d-%b-%Y') AS Salary_Date
,(SELECT DAY(LAST_DAY(CONCAT(hsh.SalaryYear,'-',hsh.SalaryMonth,'-','01')))) AS MonthDays
,hsh.`AbsentDays`
,hsh.`WorkedDays`
,FORMAT(hsh.`currentsalary`,2) AS BasicSalary
,FORMAT(hsh.`PT_Amount`,2) PT_Amount
,FORMAT(hsh.`Allowances`,2) Allowances
,FORMAT(SUM(hsh.`Extra_amount`+hsh.`extra_days_amt`+hsh.`extra_fuel_amt`+hsh.`extra_hours_amt`) ,2) AS ExtraAmt
,FORMAT(hsh.Extra_Amount_Taxable,2) AS TaxableExtras
,FORMAT(hsh.`Fuel_Amount`,2) Fuel_Amount
,FORMAT(hsh.`CommAmount`,2) CommAmount
,FORMAT(hsh.`GrossPay`,2) GrossPay
,FORMAT(hsh.`Loan`,2) Loan
,FORMAT(hsh.`Advance`,2) Advance
,FORMAT(hsh.`Tax`,2) Tax
,FORMAT(hsh.deductions ,2) AS Penalty
,FORMAT(hsh.Fuel_Card_Usage ,2) AS Fuel_Card_Usage
,FORMAT(hsh.`Total_Deduction`,2) Total_Deduction
,FORMAT(hsh.`NetPay`,2) NetPay
,CASE WHEN hsh.Ispaid = 1 THEN  'PAID' ELSE 'Un-Paid'  END AS `Status`
,FORMAT(CASE   WHEN hsh.Payment_Mode = 'Bank' THEN hsh.amount_bank ELSE 0 END,2) AS Bank
,FORMAT(CASE   WHEN hsh.Payment_Mode = 'Cheuqe' THEN hsh.amount_bank ELSE 0 END,2) AS Cheuqe
,FORMAT(CASE   WHEN hsh.Payment_Mode = 'Cash' || hsh.amount_cash >0 THEN hsh.amount_cash ELSE 0 END,2) AS Cash
,IFNULL(CONVERT(hss.Created_Date,CHAR),'N/A') PrintDate   
FROM hr_salaryprocessed_hdr hsh 
LEFT JOIN hr_salaryvouchers_status hss ON hsh.SalaryYear = hss.year AND hsh.SalaryMonth = hss.month AND hsh.Emp_No = hss.emp_no 
WHERE hsh.Emp_No=@emp_no GROUP BY hsh.`Emp_No`,MonthYear ORDER BY hsh.SalaryYear DESC,hsh.SalaryMonth DESC LIMIT 12;");
            List<MySqlParameter> _parameters = new List<MySqlParameter>();

            if(!string.IsNullOrEmpty(txtEmployeeDescription.Text))
            {
                if(LCS.CheckEmployeeExistenceInactive(txtEmployeeDescription.Text.Trim(), txtEmployeeCode.Text.Trim()))
                {
                    employeeSelected = true;
                }
            }

            if(employeeSelected)
            {
                _parameters.Add(new MySqlParameter("@emp_no", txtEmployeeCode.Text.Trim()));

            }
            else
            {
                
               

            }


            DataSet _fetchedData = DAL.ExecuteDataset(DAL.GetConnection(), CommandType.Text, sqlQuery.ToString(), _parameters.ToArray());

            if(_fetchedData != null)
            {
                
                //if(_fetchedData.Rows.Count == 0)
                //{
                //    throw new ArgumentException("No records found.");
                //}
            }
            else
            {
                throw new ArgumentException("No records found.");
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
    protected void btnReset_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.RawUrl, false);
        Context.ApplicationInstance.CompleteRequest();
    }

   



}
