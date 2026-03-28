using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Text;
using System.IO;
using System.Web.Services;
using AjaxControlToolkit;

public partial class EmpPerInfoSummary : System.Web.UI.Page
{
    public decimal newbasicSalary;


    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");

        title.Text = "Employee Personal Information Summary Report";


        DataRow dr = LCS.checkrights("004", "001", "015"); page_id = "004001015";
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
                    getdata();
                    ddlExport.Enabled = false;
                }
                else
                {

                    // if(txtJoiningToDate.Enabled)
                    if (Request[txtJoiningToDate.UniqueID] != null && _JoiningToDate.Enabled && Request[txtJoiningToDate.UniqueID].Length > 0)
                    {
                        txtJoiningToDate.Text = Request[txtJoiningToDate.UniqueID];
                        _JoiningToDate.SelectedDate = DateTime.Parse(Request[txtJoiningToDate.UniqueID], new System.Globalization.CultureInfo("EN-GB"), System.Globalization.DateTimeStyles.AssumeLocal);
                    }
                    // if(txtJoiningFromDate.Enabled)
                    if (Request[txtJoiningFromDate.UniqueID] != null && _JoiningFromDate.Enabled && Request[txtJoiningFromDate.UniqueID].Length > 0)
                    {
                        txtJoiningFromDate.Text = Request[txtJoiningFromDate.UniqueID];
                        _JoiningFromDate.SelectedDate = DateTime.Parse(Request[txtJoiningFromDate.UniqueID], new System.Globalization.CultureInfo("EN-GB"), System.Globalization.DateTimeStyles.AssumeLocal);
                    }
                    // if(txtRetirementFromDate.Enabled)

                    if (Request[txtRetirementFromDate.UniqueID] != null && _RetirementFromDate.Enabled && Request[txtRetirementFromDate.UniqueID].Length > 0)
                    {
                        txtRetirementFromDate.Text = Request[txtRetirementFromDate.UniqueID];
                        _RetirementFromDate.SelectedDate = DateTime.Parse(Request[txtRetirementFromDate.UniqueID], new System.Globalization.CultureInfo("EN-GB"), System.Globalization.DateTimeStyles.AssumeLocal);
                    }

                    // if(txtRetirementDateToDate.Enabled)
                    //  {
                    if (Request[txtRetirementDateToDate.UniqueID] != null && _RetirementDateToDate.Enabled && Request[txtRetirementDateToDate.UniqueID].Length > 0)
                    {
                        txtRetirementDateToDate.Text = Request[txtRetirementDateToDate.UniqueID];
                        _RetirementDateToDate.SelectedDate = DateTime.Parse(Request[txtRetirementDateToDate.UniqueID], new System.Globalization.CultureInfo("EN-GB"), System.Globalization.DateTimeStyles.AssumeLocal);
                    }
                    // }
                    if (!string.IsNullOrEmpty(Request[txtEmployeeCode.UniqueID]))
                    {
                        if (Request[txtEmployeeCode.UniqueID].Length > 0)
                        {
                            if (!string.IsNullOrEmpty(txtEmployeeDescription.Text))
                            {
                                txtEmployeeCode.Text = Request[txtEmployeeCode.UniqueID];
                            }
                            else
                            {

                                txtEmployeeCode.Clear();
                                txtEmployeeDescription.Clear();
                            }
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

    protected void getdata()
    {
        var workingDate = StateHelper.workingdate;
        _JoiningFromDate.SelectedDate = workingDate;
        txtJoiningFromDate.Text = workingDate.ToString("dd/MM/yyyy");

        _JoiningToDate.SelectedDate = workingDate;
        txtJoiningToDate.Text = workingDate.ToString("dd/MM/yyyy");

        _RetirementFromDate.SelectedDate = workingDate;
        txtRetirementFromDate.Text = workingDate.ToString("dd/MM/yyyy");

        _RetirementDateToDate.SelectedDate = workingDate;
        txtRetirementDateToDate.Text = workingDate.ToString("dd/MM/yyyy");

        //bindCombo(ddlDepartments);

        txtJoiningFromDate.Enabled = false;
        txtJoiningToDate.Enabled = false;
        txtRetirementDateToDate.Enabled = false;
        txtRetirementFromDate.Enabled = false;
        cbJoiningDate.Checked = false;
        cbRetirement.Checked = false;
        txtEmployeeDescription.Enabled = true;

        BindParentDept();

    }

    protected void btnreset_Click(object sender, EventArgs e)
    {

        Response.Redirect(Request.RawUrl, false);
        Context.ApplicationInstance.CompleteRequest();
    }

    protected void checkBoxDate_CheckedChanged(object sender, EventArgs e)
    {

        txtJoiningFromDate.Enabled = cbJoiningDate.Checked;
        txtJoiningToDate.Enabled = cbJoiningDate.Checked;
    }
    protected void btnSave_Click(object sender, EventArgs e)
    {
        try
        {

            List<MySqlParameter> _parameters = new List<MySqlParameter>();

            //List<MySqlParameter> _parameters11 = new List<MySqlParameter>();
            //_parameters11.Add(new MySqlParameter("@emptest", txtEmployeeCode.Text));
            //if (txtEmployeeCode.Text != "")
            //{
            //     newbasicSalary = NewBasicSalary(Convert.ToInt32(txtEmployeeCode.Text.ToString()));
            //    _parameters.Add(new MySqlParameter("@newbasicSalary", newbasicSalary));
            //}



            bool employeeSelected = false;
            string criteria = "''";
            StringBuilder sqlQuery = new StringBuilder();
            sqlQuery.Append(@"   
SELECT
DISTINCT  empDet.Emp_No,
empDet.Name,
empDet.F_Name,
 rz.Region,
rz.FullName AS Zone,
UPPER(cities.FullName)  City,
UPPER(cities.CityType) CityType,
loc.LocationName,
empDet.`APPOINT_DATE`  AS Appoint_Date,
empDet.`LEFT_DATE`  AS Left_Date ,
et.LeavingReason,
empDet.`BIRTH_DATE`  AS Birth_Date ,
TIMESTAMPDIFF(YEAR, DATE(empDet.`BIRTH_DATE`), CURDATE()) AS AgeTillToday,
UPPER(empDet.NATIONALITY) AS Nationality,
UPPER(empDet.RELIGION) AS  Religion,
empDet.NIC_NO AS CNIC,
empDet.MARK_OF_ID AS Mark_Of_Identification,
empDet.P_ADDRESS_1 AS Current_Address,
empDet.EMAIL_ADD AS P_Email,
empDet.CELL_CONTACT_1 AS P_Contact,
empDet.EMERG_CONTACT_1 AS Emerg_Contact_1,
empDet.EMERG_CONTACT_2 AS Emerg_Contact_2,
(CASE empDet.MARITAL_STATUS
WHEN 'S' THEN 'Single' ELSE 'Married'
END) Martial_Status,
empDet.BLOOD_GRP AS Blood_Group,

(CASE empDet.GENDER
WHEN 'M' THEN 'Male' ELSE 'Female'
END) Gender,

(SELECT j.FullName FROM hr_employeejobdetails jobDet 
INNER JOIN hr_jobs j ON jobDet.JobCode = j.Code 
WHERE jobDet.EMP_NO=empDet.EMP_NO
ORDER BY jobDet.Created_Date DESC
LIMIT 1) AS Designation,
divis.Name AS BussinessUnit,
bu.Name AS Division,
pd.PDName AS Department,
subdept.FullName AS Sub_Dept,
empDet.NTN_NO,
empDet.EOBI_NO,
sd.Name AS ShiftTiming,
sd.TotalHours AS ShiftHours,
(SELECT
empTyp.FullName
FROM hr_employeetype empTyp
WHERE empTyp.Code = empDet.EMPLOYEE_TYPE) Employement_Type,

(SELECT
tp.TPName
FROM thirdparty tp
WHERE tp.TPID= empDet.ThirdPartyID) Vendor,
 
CASE WHEN empDet.IsConfirmed = 1 THEN 'Permenant' WHEN empDet.JobTypeId = 0 THEN 'On Probation' ELSE '' END AS Prob_Status,


CASE WHEN empDet.JobTypeId = 1 THEN 'FULL TIME' WHEN empDet.JobTypeId = 2 THEN 'PART TIME' ELSE '' END AS Job_Mode,
IF(empDet.IsExecutive=1,'Executive','Normal') AS Payroll_Type,
empDet.`generate_salary` AS Generate_Salary,
-- sal.Payment_Mode,

    CASE 
        WHEN S.Current_Flag = 'C' THEN 'Cash'
        WHEN S.Current_Flag = 'B' THEN 'Bank'
        ELSE 'Cheque'
    END AS PaymentMode,

IFNULL(fd.`Fuel_Mode`,'') AS Fuel_Mode,
IFNULL(fd.`Fuel_Pday`,0) AS Fuel_Value,

 -- (SELECT GetOtherFixedExtras(empDet.`Emp_No`)) AS OtherExtraFixed,
empDet.`OtherExtraFixed`,

  -- (SELECT SalaryAdjustmentExtraFixed(empDet.`Emp_No`)) AS SalaryAdjustmentExtraFixed,
empDet.`SalaryAdjustmentExtraFixed`,
  -- (SELECT TotalFixedGross(empDet.`Emp_No`)) AS TotalFixedGross,
empDet.`TotalFixedGross`,

  -- (SELECT NewBasicSalary(empDet.`Emp_No`,NOW()))as NewBasicSalary,
empDet.`NewBasicSalary`,
 -- (SELECT `FixGrossSalary`(empDet.`Emp_No`)) AS FixGrossSalary,
empDet.`FixGrossSalary`,


 -- GetCurrentSalary(empDet.emp_no, NOW()) AS BasicSalary,
empDet.`BasicSalary`,

-- IFNULL(sal.CurrentSalary,GetCurrentSalary(empDet.emp_no, NOW())) AS   BasicSalary,

(SELECT IFNULL(SUM(IFNULL(adDet.Fix_Amount, 0)), 0) AS Allownces FROM `hr_employeead_details` ad
LEFT JOIN hr_allow_ded_details adDet ON ad.AD_Code = adDet.Code  AND ad.EffectiveTo IS NULL  AND ad.`IsFixedAllownce` = 1
WHERE ad.`Emp_No` = empDet.emp_no) AS Fix_Allowance,

(SELECT IFNULL(SUM(IFNULL(adDet.Fix_Amount, 0)), 0) AS Allownces FROM `hr_employeead_details` ad
LEFT JOIN hr_allow_ded_details adDet ON ad.AD_Code = adDet.Code  AND ad.EffectiveTo IS NULL  AND ad.`IsFixedAllownce` = 0
WHERE ad.`Emp_No` = empDet.emp_no 
 AND adDet.FullName NOT LIKE 'Communication%'
 AND adDet.FullName NOT LIKE 'Vehicle%'
 AND adDet.FullName NOT LIKE 'Conveyance%'
 AND adDet.FullName NOT LIKE 'Outstation%'
 AND adDet.FullName NOT LIKE 'Wardrobe%'
  AND adDet.FullName NOT LIKE 'Attendance%'
AND adDet.FullName NOT LIKE 'Performance%'
AND adDet.FullName NOT LIKE 'Education%'
AND adDet.FullName NOT LIKE 'Repair%'
 AND adDet.Type = 'A'
 ) AS Other_Allowance,

IFNULL((SELECT Amount FROM  hr_employee_parttime WHERE Emp_no  =empDet.emp_no AND ToDate IS NULL LIMIT 1 ),0) AS PT_Allowance,

(SELECT IFNULL(SUM(IFNULL(adDet.Fix_Amount, 0)), 0) AS Allownces FROM `hr_employeead_details` ad
LEFT JOIN hr_allow_ded_details adDet ON ad.AD_Code = adDet.Code  AND ad.EffectiveTo IS NULL  AND ad.`IsFixedAllownce` = 0
WHERE ad.`Emp_No` = empDet.emp_no AND adDet.FullName LIKE 'Attendance%') AS Attendance_Allowance,

(SELECT IFNULL(SUM(IFNULL(adDet.Fix_Amount, 0)), 0) AS Allownces FROM `hr_employeead_details` ad
LEFT JOIN hr_allow_ded_details adDet ON ad.AD_Code = adDet.Code  AND ad.EffectiveTo IS NULL  AND ad.`IsFixedAllownce` = 0
WHERE ad.`Emp_No` = empDet.emp_no AND adDet.FullName LIKE 'Conveyance%') AS Conveyance_Allowance,


(SELECT IFNULL(SUM(IFNULL(adDet.Fix_Amount, 0)), 0) AS Allownces FROM `hr_employeead_details` ad
LEFT JOIN hr_allow_ded_details adDet ON ad.AD_Code = adDet.Code  AND ad.EffectiveTo IS NULL  AND ad.`IsFixedAllownce` = 0
WHERE ad.`Emp_No` = empDet.emp_no AND adDet.FullName LIKE 'Communication%') AS Communication_Allowance,

(SELECT IFNULL(SUM(IFNULL(adDet.Fix_Amount, 0)), 0) AS Allownces FROM `hr_employeead_details` ad
LEFT JOIN hr_allow_ded_details adDet ON ad.AD_Code = adDet.Code  AND ad.EffectiveTo IS NULL  AND ad.`IsFixedAllownce` = 0
WHERE ad.`Emp_No` = empDet.emp_no AND adDet.FullName LIKE 'Wardrobe%') AS Wardrobe_Allowance,



(SELECT IFNULL(SUM(IFNULL(adDet.Fix_Amount, 0)), 0) AS Allownces FROM `hr_employeead_details` ad
LEFT JOIN hr_allow_ded_details adDet ON ad.AD_Code = adDet.Code  AND ad.EffectiveTo IS NULL  AND ad.`IsFixedAllownce` = 0
WHERE ad.`Emp_No` = empDet.emp_no AND adDet.FullName LIKE 'Vehicle%') AS Vehicle_Allowance,



(SELECT IFNULL(SUM(IFNULL(adDet.Fix_Amount, 0)), 0) AS Allownces FROM `hr_employeead_details` ad
LEFT JOIN hr_allow_ded_details adDet ON ad.AD_Code = adDet.Code  AND ad.EffectiveTo IS NULL  AND ad.`IsFixedAllownce` = 0
WHERE ad.`Emp_No` = empDet.emp_no AND adDet.FullName LIKE 'Outstation%') AS Outstation_Allowance,


(SELECT IFNULL(SUM(IFNULL(adDet.Fix_Amount, 0)), 0) AS Allownces FROM `hr_employeead_details` ad
LEFT JOIN hr_allow_ded_details adDet ON ad.AD_Code = adDet.Code  AND ad.EffectiveTo IS NULL  AND ad.`IsFixedAllownce` = 0
WHERE ad.`Emp_No` = empDet.emp_no AND adDet.Code = '000061') AS EOBI_Deduction,

(SELECT IFNULL(SUM(IFNULL(adDet.Fix_Amount, 0)), 0) AS Allownces FROM `hr_employeead_details` ad
LEFT JOIN hr_allow_ded_details adDet ON ad.AD_Code = adDet.Code  AND ad.EffectiveTo IS NULL  AND ad.`IsFixedAllownce` = 0
WHERE ad.`Emp_No` = empDet.emp_no AND adDet.Code IN ('007234','009177','009178','009421','013147', '013148', '013149', '013150', '013151') ) AS Medical_Deduction, -- 007234 


  CONCAT(
    EXTRACT(YEAR FROM FROM_DAYS(TO_DAYS(NOW()) - TO_DAYS(empDet.`Appoint_Date`) 
      + TO_DAYS(STR_TO_DATE('1600-01-01', '%Y-%m-%d')))) - 1600, ' Years, ',
    EXTRACT(MONTH FROM FROM_DAYS(TO_DAYS(NOW()) - TO_DAYS(empDet.`Appoint_Date`) 
      + TO_DAYS(STR_TO_DATE('1600-01-01', '%Y-%m-%d')))) - 1, ' Months, ',
    EXTRACT(DAY FROM FROM_DAYS(TO_DAYS(NOW()) - TO_DAYS(empDet.`Appoint_Date`) 
      + TO_DAYS(STR_TO_DATE('1600-01-01', '%Y-%m-%d')))) - 1, ' Days'
  ) AS JobDuration,


empDet.Comments
FROM hr_employeepersonaldetail empDet 
 ");


            if (cbRetirement.Checked)
            {
                sqlQuery.Append(@" INNER JOIN hr_city cities ON cities.Code = empDet.P_CITY_CODE 
INNER JOIN `hr_regionalzones` rz ON rz.Code = cities.RZoneCode
INNER JOIN lcs_user_location lul ON empDet.P_CITY_CODE=lul.city_code

INNER JOIN hr_employeedepartmentdetails deptDet ON deptDet.Emp_no = empDet.Emp_no AND deptDet.ToDate IS NOT NULL
INNER JOIN `hr_subdepartment` subdept ON subdept.SDID = deptDet.DeptCode
INNER JOIN `hr_parentdepartment` pd ON pd.PDID = subdept.ParentID

LEFT JOIN hr_employeeterminationdetails et ON et.Emp_No=empDet.Emp_No
LEFT JOIN lcs_hr.hr_employeelocationdetails ld ON empDet.EMP_NO=ld.Emp_No AND ld.ToDate IS NOT NULL
LEFT JOIN lcs_setup.locations loc ON loc.LocationID=ld.LocationId
 -- INNER JOIN lcs_Setup.zone zn ON zn.ZoneId = rz.Code
LEFT JOIN lcs_hr.`hr_employeedivisiondetails` divDet ON empDet.EMP_NO=divDet.Emp_No AND divDet.ToDate IS NOT NULL
LEFT JOIN lcs_setup.`divisions` divis ON divis.DivisionId=divDet.DivisionId
-- LEFT JOIN `hr_empbunitdetails` bud ON bud.`Emp_No` = empDet.`emp_no` AND bud.`ToDate` IS NOT NULL
LEFT JOIN `lcs_setup`.`businessunit` bu ON bu.`BUID` = pd.BUID
LEFT JOIN lcs_hr.`hr_employeeshifttimings` st ON empDet.EMP_NO=st.Emp_No AND st.ToDate IS NOT NULL
LEFT JOIN lcs_hr.`hr_shiftdetails` sd ON sd.Code=st.ShiftCode
LEFT JOIN `hr_employeefueldetails` fd ON fd.`Emp_No` = empDet.`emp_no`   AND  fd.`ToDate` IS NOT NULL
LEFT JOIN `hr_fueltype` ft ON ft.`Code` = fd.`Fcode`
-- LEFT JOIN `hr_salaryprocessed_hdr` sal ON sal.Emp_no = empDet.Emp_no 
 Inner join hr_employeesalarydetails S on S.Emp_No=empDet.Emp_No 
-- left join hr_employeesalarydetails S on S.Emp_No=empDet.Emp_No 
WHERE empDet.`LEFT_DATE` IS NOT NULL");
            }
            else
            {
                sqlQuery.Append(@" INNER JOIN hr_city cities ON cities.Code = empDet.P_CITY_CODE 
INNER JOIN `hr_regionalzones` rz ON rz.Code = cities.RZoneCode
INNER JOIN lcs_user_location lul ON empDet.P_CITY_CODE=lul.city_code
INNER JOIN hr_employeedepartmentdetails deptDet ON deptDet.Emp_no = empDet.Emp_no AND deptDet.ToDate IS NULL
INNER JOIN `hr_subdepartment` subdept ON subdept.SDID = deptDet.DeptCode
INNER JOIN `hr_parentdepartment` pd ON pd.PDID = subdept.ParentID
LEFT JOIN hr_employeeterminationdetails et ON et.Emp_No=empDet.Emp_No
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
-- LEFT JOIN `hr_salaryprocessed_hdr` sal ON sal.Emp_no = empDet.Emp_no
 Inner join hr_employeesalarydetails S on S.Emp_No=empDet.Emp_No 
-- left join hr_employeesalarydetails S on S.Emp_No=empDet.Emp_No 
WHERE empDet.`LEFT_DATE` IS NULL ");
            }


            //if (ddlDepartments.SelectedValue != "00" && !string.IsNullOrEmpty(ddlDepartments.SelectedValue))
            //{
            //    sqlQuery.Append(" INNER JOIN hr_employeedepartmentdetails deptDet ON deptDet.Emp_no = empDet.Emp_no AND deptDet.ToDate IS NULL ");
            //}
            //sqlQuery.Append(" WHERE  lul.userid=@userID");



            // List<MySqlParameter> _parameters = new List<MySqlParameter>();
            _parameters.Add(new MySqlParameter("@userID", StateHelper.userid));

            if (!string.IsNullOrEmpty(txtEmployeeDescription.Text))
            {
                if (LCS.CheckEmployeeExistence(txtEmployeeDescription.Text.Trim(), txtEmployeeCode.Text.Trim()))
                {
                    employeeSelected = true;
                }
            }

            if (employeeSelected)
            {
                sqlQuery.Append(" AND empDet.emp_no=@emp_no");
                _parameters.Add(new MySqlParameter("@emp_no", txtEmployeeCode.Text.Trim()));
                criteria += string.Format("Emp_No : {0}", txtEmployeeCode.Text).ToNewLine();
            }
            else
            {
                if (!string.IsNullOrEmpty(ddlZone.SelectedValue) && ddlZone.SelectedValue != "00")
                {
                    sqlQuery.Append(" AND rz.Code=@zone ");
                    _parameters.Add(new MySqlParameter("@zone", ddlZone.SelectedValue.Trim()));
                }
                if (!string.IsNullOrEmpty(dropDownCity.SelectedValue) && dropDownCity.SelectedValue != "00")
                {
                    sqlQuery.Append(" AND cities.Code=@cityID ");
                    _parameters.Add(new MySqlParameter("@cityID", dropDownCity.SelectedValue.Trim()));
                    criteria += string.Format("City : {0}", dropDownCity.SelectedItem.Text.Trim()).ToNewLine();
                }
                else
                {
                    sqlQuery.Append(string.Format(" AND cities.Code in (SELECT city_code FROM `lcs_user_location` WHERE Userid = '" + StateHelper.userid + "') "));
                    criteria += string.Format("City : {0}", dropDownCity.SelectedItem.Text.Trim()).ToNewLine();
                }
                if (!string.IsNullOrEmpty(ddlPDept.SelectedValue) && ddlPDept.SelectedValue != "0")
                {
                    sqlQuery.Append(" AND subdept.ParentID=@PDID ");
                    _parameters.Add(new MySqlParameter("@PDID", ddlPDept.SelectedValue.Trim()));
                    criteria += string.Format("Department : {0}", ddlPDept.SelectedItem.Text.Trim()).ToNewLine();
                }
                if (!string.IsNullOrEmpty(ddlDepartments.SelectedValue) && ddlDepartments.SelectedValue != "0")
                {
                    sqlQuery.Append(" AND subdept.SDID=@SID ");
                    _parameters.Add(new MySqlParameter("@SID", ddlDepartments.SelectedValue.Trim()));
                    criteria += string.Format("Sub Department : {0}", ddlDepartments.SelectedItem.Text.Trim()).ToNewLine();
                }
            }

            #region comment code some condtions
            //else
            //{
            //    if (!string.IsNullOrEmpty(ddlZone.SelectedValue) && ddlZone.SelectedValue != "00")
            //    {
            //        sqlQuery.Append(" AND rz.`Code`=@zoneID");
            //        _parameters.Add(new MySqlParameter("@zoneID", ddlZone.SelectedValue.Trim()));
            //        //  sqlQuery += " AND z.`Code`  = '" + ddlZone.SelectedValue + "' ";
            //    }
            //    if (dropDownCity.SelectedValue != "00" && !string.IsNullOrEmpty(dropDownCity.SelectedValue))
            //    {


            //        if (ddlDepartments.SelectedValue != "0" && !string.IsNullOrEmpty(ddlDepartments.SelectedValue))
            //        {
            //            /* Incase user selects both city and department */


            //            /* Filtering data for query */
            //            sqlQuery.Append(" AND empDet.P_CITY_CODE=@userCityID");//selected city ID
            //            sqlQuery.Append(" AND deptDet.DeptCode=@DeptCode");//selected department ID
            //            _parameters.Add(new MySqlParameter("@userCityID", dropDownCity.SelectedValue.Trim()));
            //            _parameters.Add(new MySqlParameter("@DeptCode", ddlDepartments.SelectedValue.Trim()));

            //            /* Criteria for report printing */
            //            criteria += string.Format("City : {0}", dropDownCity.SelectedItem.Text.Trim()).ToNewLine();
            //            criteria += string.Format("Department : {0}", ddlDepartments.SelectedItem.Text.Trim()).ToNewLine();
            //        }
            //        else
            //        {
            //            /* Incase user selects city but no department*/

            //            /* Filtering data for query */
            //            sqlQuery.Append(" AND empDet.P_CITY_CODE=@userCityID");//selected city ID

            //            _parameters.Add(new MySqlParameter("@userCityID", dropDownCity.SelectedValue.Trim()));


            //            /* Criteria for report printing */
            //            criteria += string.Format("City : {0}", dropDownCity.SelectedItem.Text.Trim()).ToNewLine();
            //            criteria += string.Format("Department : {0}", "All").ToNewLine();

            //        }
            //    }
            //    else
            //    {
            //        /* Criteria for report printing */
            //        criteria += string.Format("City : {0}", "All").ToNewLine();
            //        criteria += string.Format("Department : {0}", "All").ToNewLine();
            //    }
            //}
            #endregion
            if (cbJoiningDate.Checked)
            {
                sqlQuery.Append(" and empDet.APPOINT_DATE BETWEEN '" + _JoiningFromDate.SelectedDate.Value.ToString("yyyy-MM-dd") + "' AND '" + _JoiningToDate.SelectedDate.Value.ToString("yyyy-MM-dd") + "'");
                //_parameters.Add(new MySqlParameter("@appointFrom", _JoiningFromDate.SelectedDate.Value));
                //_parameters.Add(new MySqlParameter("@appointTo", _JoiningToDate.SelectedDate.Value));
                criteria += string.Format("Joining : {0} To {1}", _JoiningFromDate.SelectedDate.Value.ToString("dd-MM-yyyy"), _JoiningToDate.SelectedDate.Value.ToString("dd-MM-yyyy")).ToNewLine();
            }

            if (cbRetirement.Checked)
            {
                sqlQuery.Append(" and empDet.LEFT_DATE BETWEEN '" + _RetirementFromDate.SelectedDate.Value.Date.ToString("yyyy-MM-dd") + "' AND '" + _RetirementDateToDate.SelectedDate.Value.ToString("yyyy-MM-dd") + "'");
                //_parameters.Add(new MySqlParameter("@retireFrom", _RetirementFromDate.SelectedDate.Value));
                //_parameters.Add(new MySqlParameter("@retireTo", _RetirementDateToDate.SelectedDate.Value));
                criteria += string.Format("Retirement : {0} To {1}", _RetirementFromDate.SelectedDate.Value.ToString("dd-MM-yyyy"), _RetirementDateToDate.SelectedDate.Value.ToString("dd-MM-yyyy")).ToNewLine();
            }
            if (!cbRetirement.Checked && string.IsNullOrEmpty(txtEmployeeDescription.Text))
            {
                sqlQuery.Append("  AND empDet.EMP_STATUS = 'A'");
            }

            if (StateHelper.user_role != "023" && StateHelper.user_role != "006")
            {
                sqlQuery.Append(" AND empDet.isExecutive = b'0'");
            }
            //else
            //{
            //    sqlQuery.Append(" AND empDet.isExecutive = b'0'");
            //}


            sqlQuery.Append(@"GROUP BY empDet.Emp_No, empDet.Name, empDet.F_Name, rz.Region, rz.FullName, cities.FullName, loc.LocationName, empDet.NATIONALITY, empDet.RELIGION, empDet.NIC_NO, empDet.MARK_OF_ID, empDet.P_ADDRESS_1, empDet.EMAIL_ADD, empDet.CELL_CONTACT_1, empDet.EMERG_CONTACT_1, empDet.BLOOD_GRP, empDet.GENDER, divis.Name, bu.Name, pd.PDName, subdept.FullName");
            // sqlQuery.Append(@" ORDER BY cities.Code ASC, empDet.emp_no ASC;");



            DataTable _fetchedData = DAL.ExecuteDataTable(DAL.GetConnection(), CommandType.Text, sqlQuery.ToString(), _parameters.ToArray());

            if (_fetchedData != null)
            {
                if (_fetchedData.Rows.Count == 0)
                {
                    throw new ArgumentException("No records found.");
                }
            }
            else
            {
                throw new ArgumentException("No records found.");
            }


            if (ddlExport.SelectedValue != "1")
            {

                ReportsClass rptClass = new ReportsClass(
                    _fetchedData.Copy(),
                    @"Rpts\empPerDetLHR.rpt",
                    "Employee Personal Information Summary",
                    "Leopards Courier Service Pvt. Ltd",
                    (Export)ddlExport.SelectedIndex,
                    Response
                    );


                rptClass.Criteria = criteria;
                rptClass.PrintReport();
            }
            else
            {

                LCS.ExportToExcel(_fetchedData, Response, "EmployeePersonalInformationSummary", Context);



            }


        }
        catch (ArgumentException ex)
        {
            message(ex.Message, true);
        }
        catch (Exception ex)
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

    protected void cbRetirement_CheckedChanged(object sender, EventArgs e)
    {

        txtRetirementDateToDate.Enabled = cbRetirement.Checked;
        txtRetirementFromDate.Enabled = cbRetirement.Checked;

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

    protected void ddlPDept_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindSubDept();
    }

    protected void btnView_Click(object sender, EventArgs e)
    {

    }


    public decimal CurrentBasicSalary(int empno)
    {
        GLService service = new GLService();
        var serviceResult = service.EmployeeBasicAndNetSalary(empno.ToString("00000000000000"), Convert.ToInt32(empno).ToString("00000000000000"), DateTime.Now.ToString());

        if (serviceResult != "0")
        {
            var splitedValue = serviceResult.Split('~');
            decimal NewbSal = Convert.ToDecimal(splitedValue[0]);
            return NewbSal;
        }

        // Return 0 if serviceResult is "0" or if any issues occur
        return 0m;
    }

    public decimal SalaryAdjustmentExtraFixed(int empno)
    {
        decimal station = 0m;

        using (var _connection = DAL.GetConnection())
        {
            // Define the query with a parameter placeholder
            string query = @"
        SELECT COALESCE(SUM(a.Amount), 0) 
        FROM hr_employee_extras_fixed a
        WHERE a.Emp_no = @EmpNo
          AND a.Extra_TypeID = 33 
          AND a.ToDate IS NULL";

            // Define the parameter and its value
            var parameters = new[]
            {
            new MySqlParameter("@EmpNo", SqlDbType.Int) { Value = empno.ToString("00000000000000") }
        };

            // Execute the query and convert the result to decimal
            var result = DAL.ExecuteScalar(_connection, CommandType.Text, query, parameters);
            if (result != null)
            {
                station = Convert.ToDecimal(result);
            }
        }

        return station;
    }

    public decimal TotalFixedGross(int empno)
    {
        decimal totalFixedGross = 0m;

        using (var _connection = DAL.GetConnection())
        {
            // Define the query with parameter placeholders
            string query = @"
        SELECT 
    (
        COALESCE(
            (SELECT SUM(a.Amount) 
             FROM hr_employee_extras_fixed a 
             WHERE a.Emp_no = hr.Emp_No AND a.Extra_TypeID = 33 AND a.ToDate IS NULL
            ), 0
        ) 
        + 
        COALESCE(
            (SELECT FixGrossSalary(hr.Emp_No)
            ), 0
        )
    ) AS TotalAmount
FROM 
    hr_employeepersonaldetail hr
WHERE 
    hr.Emp_No = @EmpNo;
        ";

            // Define parameters
            var parameters = new[]
            {
            new MySqlParameter("@EmpNo", SqlDbType.Int) { Value = empno }
        };

            // Execute the query and convert the result to decimal
            var result = DAL.ExecuteScalar(_connection, CommandType.Text, query, parameters);
            if (result != null)
            {
                totalFixedGross = Convert.ToDecimal(result);
            }

            return totalFixedGross;
        }
    }

    public decimal NewBasicSalary(int empno)
    {
        // Call the methods to get the current basic salary and the salary adjustments
        decimal basicSalary = CurrentBasicSalary(empno);
        decimal adjustment = SalaryAdjustmentExtraFixed(empno);

        decimal totalSalary;
        decimal totalfixedgross = TotalFixedGross(empno);
        if (totalfixedgross >= 40000)
        {
            totalSalary = basicSalary + adjustment * 65 / 100;
        }
        // Add the two values together
        else
        {
            totalSalary = basicSalary + adjustment * 80 / 100;

        }

        // Return the combined total
        return totalSalary;
    }
}
