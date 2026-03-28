using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Text;
using Dapper;
using System.Text.RegularExpressions;
using Excel;
using System.IO;
using ExcelDataReader;
using OfficeOpenXml;
using System.Globalization;

public partial class EmployeeSalaryDetails : Page
{

    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Employee Salary Details";
        DataRow dr = LCS.checkrights("003", "002", "004"); page_id = "003002004";
        if (dr != null)
        {
            StateHelper.Insert = dr[0].ToString();
            StateHelper.Update = dr[1].ToString();
            StateHelper.Delete = dr[2].ToString();
            StateHelper.isAdmin = dr[3].ToString();
        }
        else
        {
            Response.Redirect("~/home.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
        }
    }
    #region Common Function
    public void SetColumns()
    {
        DataTable dt = new DataTable();
        dt.Columns.Add("text", typeof(string));
        dt.Columns.Add("value", typeof(string));

        int coulm = dg1.Columns.Count;
        for (int i = 0; i < coulm; i++)
        {

            if (dg1.Columns[i].HeaderText != "")
            {
                DataRow dr = dt.NewRow();
                dr[0] = dg1.Columns[i].HeaderText;
                dr[1] = dg1.Columns[i].SortExpression;
                dt.Rows.Add(dr);
            }
        }
        ddlsearch.DataSource = dt;
        ddlsearch.DataTextField = "text";
        ddlsearch.DataValueField = "value";
        ddlsearch.DataBind();
    }
    protected void btnSearch_click(object sender, EventArgs e)
    {
        try
        {
            DataTable dt = GetGridData(DAL.GetConnection());
            DataView dv = new DataView(dt);
            StringBuilder sb = new StringBuilder();
            if (ddlsearch.SelectedItem.Text != "All")
            {

                if (dv.Table.Columns[ddlsearch.SelectedValue].DataType != typeof(String))
                {
                    sb.Append(string.Concat("CONVERT(", dv.Table.Columns[ddlsearch.SelectedValue], ", System.String)"));
                    sb.Append(string.Concat(" LIKE '%", txtsearch.Text.Trim(), "%'"));
                    dv.RowFilter = sb.ToString();
                }
                else
                {
                    dv.RowFilter = ddlsearch.SelectedValue + "  like '%" + txtsearch.Text.Trim() + "%'";
                }
            }
            else
            {
                sb.Append(" 1=1 and( ");
                int counter = 1;
                foreach (DataColumn col in dv.Table.Columns)
                {
                    if (counter > 1)
                    {
                        sb.Append(" or ");
                    }
                    sb.Append(string.Concat(" CONVERT(", col.ColumnName, ", System.String)"));
                    sb.Append(string.Concat(" LIKE '%", txtsearch.Text.Trim(), "%'"));
                    counter++;
                }
                sb.Append(" )");
                dv.RowFilter = sb.ToString();
            }
            if (dv.Count == 0)
            {
                dv = dt.DefaultView;
                message("Record not found.", true);
            }
            dg1.DataSource = dv;
            dg1.DataBind();
            Session[page_id] = dv.ToTable();
        }
        catch (Exception ex)
        {
            ErrorLogger.LogError(ex);
            message("Error Occurred.", true);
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
    protected void buttonscheck()
    {
        btnsave.Enabled = false;
        btnupdate.Enabled = false;
        btndelete.Enabled = false;
        if (ModeUpdate.Value == "0")
        {
            if (StateHelper.Insert == "1")
            {
                btnsave.Enabled = true;
            }
        }
        else
        {
            if (StateHelper.Update == "1")
            {
                btnupdate.Enabled = true;
            }
            if (StateHelper.Delete == "1")
            {
                btndelete.Enabled = true;
            }
        }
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
                    if (Session["UploadSuccessMessage"] != null)
                    {
                        lblMessages.Text = Session["UploadSuccessMessage"].ToString();
                        lblMessages.Visible = true;

                        Session.Remove("UploadSuccessMessage");
                    }
                    List<string> allowedUserIds = new List<string> { "135", "125", "163" };
                    pnlUploader.Visible = allowedUserIds.Contains(StateHelper.userid);
                    Session[page_id] = null;
                    getdata();
                    SetColumns();
                    buttonscheck();
                }
                else
                {
                    //if (txtEffectiveTo.Enabled)
                    //    if (Request[txtEffectiveTo.UniqueID].Length > 0)
                    //    {
                    //        if (!string.IsNullOrEmpty(Request[txtEffectiveTo.UniqueID]))
                    //        {
                    //            DateTime t;

                    //            if (DateTime.TryParse(Request[txtEffectiveTo.UniqueID], new System.Globalization.CultureInfo("EN-GB"), System.Globalization.DateTimeStyles.AssumeLocal, out t))
                    //            {
                    //                txtEffectiveTo.Text = Request[txtEffectiveTo.UniqueID];
                    //                _effectiveTo.SelectedDate = t;
                    //            }

                    //        }
                    //    }
                    if (txtEffectiveFrom.Enabled)
                        if (Request[txtEffectiveFrom.UniqueID].Length > 0)
                        {
                            txtEffectiveFrom.Text = Request[txtEffectiveFrom.UniqueID];
                            _effectiveFrom.SelectedDate = DateTime.Parse(Request[txtEffectiveFrom.UniqueID], new System.Globalization.CultureInfo("EN-GB"), System.Globalization.DateTimeStyles.AssumeLocal);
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
    private static DataTable GetGridData(MySqlConnection con)
    {
        var sqlQuery = @"SELECT
           hr.`Code`,
           hr.`Emp_No`,
           empdet.`NAME`,
           hr.`SalaryAmount`,
           hr.IncrementAmount,
           hr.`amtCash`,
           case hr.Current_Flag WHEN 'C' then 'Cash' WHEN 'Q' then 'Cheque' else 'Bank' END Mode
     
         FROM
           `hr_employeesalarydetails` hr INNER JOIN `hr_employeepersonaldetail` empDet ON hr.`Emp_No`=empDet.`EMP_NO` INNER JOIN lcs_user_location lul ON empDet.P_CITY_CODE = lul.city_code WHERE lul.userid = '" + StateHelper.userid + "' order by hr.`Code` desc";

        /* Binding Grid */
        DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, sqlQuery);
        return dt;
    }
    private void BindGridData(MySqlConnection con)
    {
        DataTable dt = GetGridData(con);
        if (dt != null)
        {
            if (dt.Rows.Count == 0)
            {
                dt.Rows.Add(dt.NewRow());
                dg1.DataSource = dt;
                dg1.PageIndex = 0;
                dg1.DataBind();
                dg1.Rows[0].Visible = false;
            }
            else
            {
                dg1.DataSource = dt;
                dg1.PageIndex = 0;
                dg1.DataBind();
            }
        }

        Session[page_id] = dt;

    }

    protected void getdata()
    {

        txtSalaryDetailCode.Text = "Auto Generated";
        txtComments.Text = "";
        txtEmployeeCode.Text = "";
        txtSalaryAmount.Text = "";
        txtEmployeeDescription.Text = "";
        txtEffectiveFrom.Text = "";
        txtAmountCash.Text = "";
        txtIncrementAmount.Text = "";
        //  txtEffectiveTo.Text = "";
        rdbCash.Checked = true;
        rdbBank.Checked = false;
        rdbchk.Checked = false;
        banktax.Visible = false;
        txtEmployeeDescription.Enabled = true;
        txtSalaryAmount.Enabled = true;
        txtIncrementAmount.Enabled = true;
        txtEffectiveFrom.Enabled = true;
        txtbasicsalary.Clear();
        txtGrossSalary.Clear();
        _effectiveFrom.SelectedDate = StateHelper.workingdate;
        // _effectiveTo.SelectedDate = null;
        rdbCash_CheckedChanged(null, null);

        ModeUpdate.Value = "0";

        try
        {
            using (var con = DAL.GetConnection())
            {
                BindGridData(con);
            }
        }
        catch (Exception ex)
        {
            throw new ArgumentException("Error while fetching data from database.");
        }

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
                    txtEmployeeDescription.Text = result[0].Split('~')[1];
                    txtEmployeeCode.Text = result[1];
                    txtSalaryAmount.Focus();
                }
            }
        }
        catch
        {
            //do nothing.
        }
    }

    public void clearFeild()
    {
        txtsalaryadj.Text = string.Empty;
        txtAmountCash.Text = string.Empty;
        txtbasicsalary.Text = string.Empty;
        txtclaimded.Text = string.Empty;
        txtComments.Text = string.Empty;
        txtEffectiveFrom.Text = string.Empty;
        txtEmployeeCode.Text = string.Empty;
        txtEmployeeDescription.Text = string.Empty;
        txteobided.Text = string.Empty;
        txtFixBasicSalary.Text = string.Empty;
        txtFuel.Text = string.Empty;
        txtGrossSalary.Text = string.Empty;
        txtHouseRent.Text = string.Empty;
        txtIncrementAmount.Text = string.Empty;
        txtMedical.Text = string.Empty;
        txtmedicalded.Text = string.Empty;
        txtOtherAllownces.Text = string.Empty;
        txtotherfixed.Text = string.Empty;
        txtsalaryadj.Text = string.Empty;
        txtSalaryAmount.Text = string.Empty;
        txtSalaryDetailCode.Text = string.Empty;
        //  txtsearch.Text = string.Empty;
        txtsessided.Text = string.Empty;
        txttotalfixedallownce.Text = string.Empty;
        txttotalgross.Text = string.Empty;
        txtUtility.Text = string.Empty;
    }
    protected void lnkCode_Click(object sender, EventArgs e)
    {
        try
        {
            clearFeild();

            LinkButton _salaryDetailCode = (LinkButton)sender;

            string __trainingCode = _salaryDetailCode.Text.Trim();

            ModeUpdate.Value = "1";
            using (var _connection = DAL.GetConnection())
            {

                string sqlQuery = @"SELECT 
  hr.`Code`,
  hr.`Emp_No`,
  empdet.`NAME`,
(SELECT COALESCE(SUM(a.Amount), 0) 
   FROM hr_employee_extras_fixed a
   WHERE a.Emp_no = hr.`Emp_No` AND a.Extra_TypeID != 33 AND a.ToDate IS NULL) AS Other_Fixed_Extras,
  
  (SELECT COALESCE(SUM(a.Amount), 0) 
   FROM hr_employee_extras_fixed a
   WHERE a.Emp_no = hr.`Emp_No` AND a.Extra_TypeID = 33 AND a.ToDate IS NULL) AS Salary_Adjustment,

(SELECT NewBasicSalary(empDet.`Emp_No`,NOW()))as NewBasicSalary,

(SELECT COALESCE(SUM(a.Fix_Amount), 0) FROM hr_allow_ded_details a INNER JOIN hr_employeead_details b ON b.AD_Code = a.Code  
WHERE b.Emp_No = hr.Emp_No AND b.IsFixedAllownce = b'0'  AND b.EffectiveTo IS NULL AND b.AD_Code IN (009178, 009177, 007234, 009421, 013147, 013148, 013149, 013150, 013151)) AS Medical_Deduction,

(SELECT COALESCE(SUM(a.Fix_Amount), 0) FROM hr_allow_ded_details a INNER JOIN hr_employeead_details b ON b.AD_Code = a.Code  
WHERE b.Emp_No = hr.Emp_No AND b.IsFixedAllownce = b'0'  AND b.EffectiveTo IS NULL AND b.AD_Code IN (000061)) AS EOBI_Deduction,

(SELECT COALESCE(SUM(a.Fix_Amount), 0) FROM hr_allow_ded_details a INNER JOIN hr_employeead_details b ON b.AD_Code = a.Code  
WHERE b.Emp_No = hr.Emp_No AND b.IsFixedAllownce = b'0'  AND b.EffectiveTo IS NULL AND b.AD_Code IN (008083,008143)) AS Internet_Deduction,

(SELECT COALESCE(SUM(a.Fix_Amount), 0) FROM hr_allow_ded_details a INNER JOIN hr_employeead_details b ON b.AD_Code = a.Code  
WHERE b.Emp_No = hr.Emp_No AND b.IsFixedAllownce = b'0'  AND b.EffectiveTo IS NULL AND b.AD_Code IN (011934)) AS SESSI_Deduction,


(
  SELECT 
    COALESCE(SUM(ad.Fix_Amount), 0) 
  FROM 
    hr_employeead_details ed 
    INNER JOIN hr_allow_ded_details ad ON ad.Code = ed.AD_Code 
  WHERE 
    ed.Emp_No = hr.Emp_No 
    AND ed.AD_Code NOT IN (000061, 011934, 008083, 008143, 007234, 009177, 009178, 009421, 013147, 013148, 013149, 013150, 013151)
    AND ed.EffectiveTo IS NULL  
    AND ad.FullName LIKE '%House Rent%'
) AS House_Rent,


(
  SELECT 
    COALESCE(SUM(ad.Fix_Amount), 0) 
  FROM 
    hr_employeead_details ed 
    INNER JOIN hr_allow_ded_details ad ON ad.Code = ed.AD_Code 
  WHERE 
    ed.Emp_No = hr.Emp_No 
    AND ed.AD_Code NOT IN (000061, 011934, 008083, 008143, 007234, 009177, 009178, 009421, 013147, 013148, 013149, 013150, 013151)
    AND ed.EffectiveTo IS NULL  
    AND ad.FullName LIKE '%Medical%'
) AS Medical,

(
  SELECT 
    COALESCE(SUM(ad.Fix_Amount), 0) 
  FROM 
    hr_employeead_details ed 
    INNER JOIN hr_allow_ded_details ad ON ad.Code = ed.AD_Code 
  WHERE 
    ed.Emp_No = hr.Emp_No 
    AND ed.AD_Code NOT IN (000061, 011934, 008083, 008143, 007234, 009177, 009178, 009421, 013147, 013148, 013149, 013150, 013151)
    AND ed.EffectiveTo IS NULL  
    AND ad.FullName LIKE '%Utility%'
) AS Utility,


(SELECT COALESCE(SUM(a.amount), 0) FROM hr_penalty_fine a 
WHERE a.Code = hr.Emp_No AND a.FineDate >= CONCAT(DATE_FORMAT(DATE_SUB(IFNULL(empDet.LEFT_DATE, CURDATE()), INTERVAL 1 MONTH), '%Y-%m'), '-26'))AS Claim_Deduction,


                  (SELECT `FixGrossSalary`(hr.`Emp_No`)) AS FixGrossSalary,
                  (SELECT `GrossSalaryWithFixAllownce`(hr.`Emp_No`)) as GrossSalaryWithFixAllownce,
                 (SELECT GetEmpFuel(hr.`Emp_No`)) AS EmpFuel,
                  (SELECT
                  ((IFNULL((SELECT Amount FROM hr_employee_parttime WHERE emp_no = hr.`Emp_No` AND
                 NOW() BETWEEN fromdate AND IFNULL(todate,'2099-08-28') ORDER BY CODE DESC LIMIT 1),0)+
                 IFNULL((SELECT  SUM(VALUE) amt 
                 FROM hr_employeeextras WHERE emp_no=hr.`Emp_No` 
                 AND YEAR=" + DateTime.Now.Year + " AND MONTH=" + DateTime.Now.Month + " AND `Extra_type`='A'),0)+ " +
                 " (IFNULL((SELECT  SUM(VALUE) amt  FROM hr_employeeextras WHERE emp_no=hr.`Emp_No`  AND YEAR=" + DateTime.Now.Year + " AND MONTH=" + DateTime.Now.Month + " AND `Extra_type`='D'),0) * ((SELECT `GetCurrentSalary`(hr.`Emp_No`,NOW()))/30))+ " +
                " (IFNULL((SELECT  SUM(VALUE) amt FROM hr_employeeextras WHERE emp_no=hr.`Emp_No` AND YEAR=" + DateTime.Now.Year + " AND MONTH=" + DateTime.Now.Month + " AND `Extra_type`='H'),0) *  ((((SELECT `GetCurrentSalary`(hr.`Emp_No`,NOW()))/30))/8)) + IFNULL((SELECT  SUM(Amount) Amount  FROM hr_employeecommissiondetails WHERE " +
                 " Emp_No = hr.`Emp_No` AND YEAR = YEAR(CURRENT_DATE()) AND MONTH = MONTH(CURRENT_DATE()) GROUP BY CommType),0.00) ) " +
                 " +(IFNULL(( SELECT SUM(`Fix_Amount`) FROM `hr_allow_ded_details` al " +
                 "     INNER JOIN `hr_employeead_details` ad ON ad.`AD_Code` = al.`Code` " +
                  "    WHERE ad.`Emp_No` = hr.`Emp_No` AND ad.IsFixedAllownce = b'0' AND al.Type='A' AND ad.AD_Code not IN ('009424', '009178', '009177', '007234', '000061','011934','008083','008143') AND ad.`EffectiveTo` IS NULL),0))  " +
                " ) ) AS OtherAllownces, hr.`EffectiveFrom`,hr.`EffectiveTo`, hr.`amtCash`,hr.`current_flag`,hr.comments " +

                " FROM `hr_employeesalarydetails` hr INNER JOIN `hr_employeepersonaldetail` empDet ON hr.`Emp_No`=empDet.`EMP_NO` " +
                " WHERE hr.`Code`=@Code order by hr.`Code` asc";

                var _salaryDetailList = DAL.ExecuteDataTable(_connection, CommandType.Text, sqlQuery, new MySqlParameter("@Code", __trainingCode));




                if (_salaryDetailList != null)
                {
                    if (_salaryDetailList.Rows.Count > 0)
                    {
                        txtSalaryDetailCode.Text = _salaryDetailList.Rows[0]["Code"].ToString();
                        txtEmployeeCode.Text = _salaryDetailList.Rows[0]["Emp_No"].ToString();
                        txtEmployeeDescription.Text = _salaryDetailList.Rows[0]["NAME"].ToString();
                        txtSalaryAmount.Text = _salaryDetailList.Rows[0]["FixGrossSalary"].ToString();
                        txtIncrementAmount.Text = _salaryDetailList.Rows[0]["FixGrossSalary"].ToString();
                        txtAmountCash.Text = _salaryDetailList.Rows[0]["amtCash"].ToString();

                        //    NewBasicSalary(Convert.ToInt32(txtEmployeeCode.Text.ToString()));

                        txtsalaryadj.Text = Math.Round(Convert.ToDecimal(_salaryDetailList.Rows[0]["Salary_Adjustment"]), 2).ToString();

                        txtnewbasicsalary.Text = Math.Round(Convert.ToDecimal(_salaryDetailList.Rows[0]["NewBasicSalary"]), 2).ToString();

                        txtinternet.Text = Math.Round(Convert.ToDecimal(_salaryDetailList.Rows[0]["Internet_Deduction"]), 2).ToString();

                        txtotherfixed.Text = Math.Round(Convert.ToDecimal(_salaryDetailList.Rows[0]["Other_Fixed_Extras"]), 2).ToString();

                        txtmedicalded.Text = Math.Round(Convert.ToDecimal(_salaryDetailList.Rows[0]["Medical_Deduction"]), 2).ToString();

                        txtclaimded.Text = Math.Round(Convert.ToDecimal(_salaryDetailList.Rows[0]["Claim_Deduction"]), 2).ToString();

                        txteobided.Text = Math.Round(Convert.ToDecimal(_salaryDetailList.Rows[0]["EOBI_Deduction"]), 2).ToString();

                        txtsessided.Text = Math.Round(Convert.ToDecimal(_salaryDetailList.Rows[0]["SESSI_Deduction"]), 2).ToString();
                        //txtHouseRent.Text = Math.Round(Convert.ToDecimal(_salaryDetailList.Rows[0]["House_Rent"]), 2).ToString();
                        //txtMedical.Text = Math.Round(Convert.ToDecimal(_salaryDetailList.Rows[0]["Medical"]), 2).ToString();
                        //txtUtility.Text = Math.Round(Convert.ToDecimal(_salaryDetailList.Rows[0]["Utility"]), 2).ToString();


                        _effectiveFrom.SelectedDate = Convert.ToDateTime(_salaryDetailList.Rows[0]["EffectiveFrom"]);
                        //if (!Convert.IsDBNull(_salaryDetailList.Rows[0]["EffectiveTo"]))
                        //{

                        //    _effectiveTo.SelectedDate = Convert.ToDateTime(_salaryDetailList.Rows[0]["EffectiveTo"].ToString());
                        //}
                        //else
                        //{
                        //    _effectiveTo.SelectedDate = null;
                        //    txtEffectiveTo.Text = "";
                        //}
                        if (_salaryDetailList.Rows[0]["current_flag"].ToString() == "C")
                        {
                            rdbCash.Checked = true;
                            rdbBank.Checked = false;
                            rdbchk.Checked = false;
                            txtAmountCash.Enabled = false;
                            banktax.Visible = false;
                        }
                        else
                        {
                            if (_salaryDetailList.Rows[0]["current_flag"].ToString() == "B")
                            {
                                rdbBank.Checked = true;
                                rdbchk.Checked = false;
                            }
                            else
                            {
                                rdbBank.Checked = false;
                                rdbchk.Checked = true;

                            }
                            rdbCash.Checked = false;
                            txtAmountCash.Enabled = true;
                            banktax.Visible = true;
                        }
                        txtComments.Text = _salaryDetailList.Rows[0]["Comments"].ToString();
                        txtEmployeeCode.Enabled = false;
                        txtEmployeeDescription.Enabled = false;

                        int curyear = DateTime.Now.Year;
                        int curmonth = DateTime.Now.Month - 1;

                        var result = DAL.ExecuteScalar(_connection, CommandType.Text, "SELECT 1 FROM hr_salaryprocessed_hdr hsh WHERE hsh.SalaryYear='" + curyear + "' AND hsh.SalaryMonth='" + curmonth + "' AND hsh.Emp_No='" + txtEmployeeCode.Text.Trim() + "'");
                        if (result != null && result != DBNull.Value)
                        {
                            txtSalaryAmount.Enabled = false;
                            txtIncrementAmount.Enabled = false;
                            txtEffectiveFrom.Enabled = false;
                        }
                        else
                        {
                            txtSalaryAmount.Enabled = true;
                            txtIncrementAmount.Enabled = true;
                            txtEffectiveFrom.Enabled = true;
                        }

                        GLService service = new GLService();
                        var serviceResult = service.EmployeeBasicAndNetSalary(txtEmployeeCode.Text.Trim(), txtEmployeeCode.Text.Trim(), DateTime.Now.ToString());
                        if (serviceResult != "0")
                        {
                            var splitedValue = serviceResult.Split('~');
                            if (splitedValue.Length == 2)
                            {
                                decimal bSal = Convert.ToDecimal(splitedValue[0]);
                                if (Convert.ToDecimal(txtSalaryAmount.Text) >= 40000)
                                {
                                    txtFixBasicSalary.Text = string.Empty;
                                    txtbasicsalary.Text = bSal.ToString();
                                }
                                else
                                {
                                    //txtbasicsalary.Text = string.Empty;
                                    //txtFixBasicSalary.Text = bSal.ToString();
                                    txtFixBasicSalary.Text = string.Empty;
                                    txtbasicsalary.Text = bSal.ToString();
                                }


                                txtGrossSalary.Text = splitedValue[1];



                            }
                            else
                            {
                                txtbasicsalary.Text = "0";
                                txtGrossSalary.Text = "0";
                            }
                            //  if (decimal.Parse(txtGrossSalary.Text) >= 40000)
                            //  {
                            decimal allAmt = 0;
                            decimal basic = 0;
                            decimal grossSal = 0;
                            //Convert.ToDecimal(_salaryDetailList.Rows[0]["FixGrossSalary"]) - (!string.IsNullOrEmpty(txtbasicsalary.Text) ?  Convert.ToDecimal(txtbasicsalary.Text) : Convert.ToDecimal(txtFixBasicSalary.Text));
                            //  var cola = Math.round((allowncesAmt - (houseRent + medical + utility + entertainment + conveyance)));

                            // if (Convert.ToDecimal(txtGrossSalary.Text) >= 40000 && string.IsNullOrEmpty(txtFixBasicSalary.Text))

                            if (Convert.ToDecimal(txtSalaryAmount.Text) >= 40000 && string.IsNullOrEmpty(txtFixBasicSalary.Text))
                            {

                                // txtbasicsalary.Text = ((Convert.ToDecimal(_salaryDetailList.Rows[0]["GrossSalaryWithFixAllownce"]) * 65) / 100).ToString();
                                txtbasicsalary.Text = Math.Round((Convert.ToDecimal(_salaryDetailList.Rows[0]["GrossSalaryWithFixAllownce"]) * 65) / 100, 2).ToString();

                                basic = Convert.ToDecimal(txtbasicsalary.Text);
                                allAmt = Convert.ToDecimal(_salaryDetailList.Rows[0]["GrossSalaryWithFixAllownce"]) - Convert.ToDecimal(txtbasicsalary.Text);

                                //txtHouseRent.Text = Math.Round((basic * 30 / 100),0).ToString("F0");
                                //txtMedical.Text = Math.Round((basic * 10 / 100),0).ToString("F0");
                                //txtUtility.Text = Math.Round((allAmt - (Convert.ToDecimal(txtHouseRent.Text) + Convert.ToDecimal(txtMedical.Text))), 0).ToString("F0");
                                txtHouseRent.Text = Math.Round(Convert.ToDecimal(_salaryDetailList.Rows[0]["House_Rent"]), 2).ToString();
                                txtMedical.Text = Math.Round(Convert.ToDecimal(_salaryDetailList.Rows[0]["Medical"]), 2).ToString();
                                txtUtility.Text = Math.Round(Convert.ToDecimal(_salaryDetailList.Rows[0]["Utility"]), 2).ToString();


                                txtFuel.Text = _salaryDetailList.Rows[0]["EmpFuel"].ToString();

                                txtOtherAllownces.Text = Math.Round(Convert.ToDecimal(_salaryDetailList.Rows[0]["OtherAllownces"]), 2).ToString();
                                grossSal = basic + allAmt + Convert.ToDecimal(txtOtherAllownces.Text) + Convert.ToDecimal(txtFuel.Text);
                                //txtGrossSalary.Text = Math.Round(grossSal, 2).ToString();



                                decimal salaryAdj = Convert.ToDecimal(txtsalaryadj.Text);
                                decimal otherFixed = Convert.ToDecimal(txtotherfixed.Text);
                                decimal fuelData = Convert.ToDecimal(txtFuel.Text);
                                decimal fixgross = Convert.ToDecimal(txtSalaryAmount.Text);

                                decimal grossSalary = Convert.ToDecimal(txtGrossSalary.Text);

                                // Sum the values
                                decimal totalGross = Math.Round(salaryAdj + fixgross, 2);

                                decimal totalgrossfixed = Math.Round(otherFixed + fuelData + totalGross, 2);
                                txtGrossSalary.Text = totalgrossfixed.ToString("F2");

                                // Assign the rounded value back to the text box as a string with 2 decimal places
                                txttotalgross.Text = totalGross.ToString("F2");



                                txttotalfixedallownce.Text = Math.Round(Convert.ToDecimal(txtHouseRent.Text) + Convert.ToDecimal(txtMedical.Text) + Convert.ToDecimal(txtUtility.Text), 2).ToString();


                            }
                            //else if (Convert.ToDecimal(txtGrossSalary.Text) < 40000 && string.IsNullOrEmpty(txtFixBasicSalary.Text))
                            else if (Convert.ToDecimal(txtSalaryAmount.Text) < 40000 && string.IsNullOrEmpty(txtFixBasicSalary.Text))
                            {

                                // txtbasicsalary.Text = ((Convert.ToDecimal(_salaryDetailList.Rows[0]["GrossSalaryWithFixAllownce"]) * 65) / 100).ToString();
                                txtbasicsalary.Text = Math.Round((Convert.ToDecimal(_salaryDetailList.Rows[0]["GrossSalaryWithFixAllownce"]) * 80) / 100, 0).ToString();

                                basic = Convert.ToDecimal(txtbasicsalary.Text);
                                allAmt = Convert.ToDecimal(_salaryDetailList.Rows[0]["GrossSalaryWithFixAllownce"]) - Convert.ToDecimal(txtbasicsalary.Text);

                                //txtHouseRent.Text = Math.Round((basic * 13.93m / 100), 0).ToString("F0");
                                //txtMedical.Text = Math.Round((basic * 2.59m / 100), 0).ToString("F0");
                                //txtUtility.Text = Math.Round((allAmt - (Convert.ToDecimal(txtHouseRent.Text) + Convert.ToDecimal(txtMedical.Text))), 0).ToString("F0");
                                txtHouseRent.Text = Math.Round(Convert.ToDecimal(_salaryDetailList.Rows[0]["House_Rent"]), 2).ToString();
                                txtMedical.Text = Math.Round(Convert.ToDecimal(_salaryDetailList.Rows[0]["Medical"]), 2).ToString();
                                txtUtility.Text = Math.Round(Convert.ToDecimal(_salaryDetailList.Rows[0]["Utility"]), 2).ToString();


                                txtFuel.Text = _salaryDetailList.Rows[0]["EmpFuel"].ToString();
                                txtOtherAllownces.Text = Math.Round(Convert.ToDecimal(_salaryDetailList.Rows[0]["OtherAllownces"]), 2).ToString();

                                // grossSal = basic + allAmt + Convert.ToDecimal(txtOtherAllownces.Text) + Convert.ToDecimal(txtFuel.Text);
                                grossSal = Convert.ToDecimal(txtGrossSalary.Text);
                                txtGrossSalary.Text = Math.Round(grossSal, 2).ToString();


                                decimal salaryAdj = Convert.ToDecimal(txtsalaryadj.Text);
                                decimal otherFixed = Convert.ToDecimal(txtotherfixed.Text);
                                decimal fuelData = Convert.ToDecimal(txtFuel.Text);
                                decimal fixgross = Convert.ToDecimal(txtSalaryAmount.Text);

                                decimal grossSalary = Convert.ToDecimal(txtGrossSalary.Text);

                                //decimal TotalFixedGross=Convert.ToDecimal
                                // Sum the values
                                decimal totalGross = Math.Round(salaryAdj + fixgross, 2);

                                decimal totalgrossfixed = Math.Round(otherFixed + fuelData + totalGross, 2);
                                //decimal totalgrossfixed = Math.Round(totalGross, 2);
                                txtGrossSalary.Text = totalgrossfixed.ToString("F2");

                                // Assign the rounded value back to the text box as a string with 2 decimal places
                                txttotalgross.Text = totalGross.ToString("F2");



                                txttotalfixedallownce.Text = Math.Round(Convert.ToDecimal(txtHouseRent.Text) + Convert.ToDecimal(txtMedical.Text) + Convert.ToDecimal(txtUtility.Text), 2).ToString();


                            }
                            else
                            {
                                //      txttotalfixedallownce.Text = Math.Round(Convert.ToDecimal(txtHouseRent.Text) + Convert.ToDecimal(txtMedical.Text) + Convert.ToDecimal(txtUtility.Text), 2).ToString();


                                txtHouseRent.Text = string.Empty;
                                txtMedical.Text = string.Empty;
                                txtUtility.Text = string.Empty;

                                txtFuel.Text = _salaryDetailList.Rows[0]["EmpFuel"].ToString();


                                txtOtherAllownces.Text = _salaryDetailList.Rows[0]["OtherAllownces"].ToString();



                                decimal salaryAdj = Convert.ToDecimal(txtsalaryadj.Text);
                                decimal otherFixed = Convert.ToDecimal(txtotherfixed.Text);
                                decimal fuelData = Convert.ToDecimal(txtFuel.Text);
                                decimal fixgross = Convert.ToDecimal(txtSalaryAmount.Text);

                                decimal totalGross = Math.Round(salaryAdj + fixgross, 2);

                                decimal totalgrossfixed = Math.Round(otherFixed + fuelData + totalGross, 2);
                                //  txtGrossSalary.Text = totalgrossfixed.ToString("F2");


                                txtGrossSalary.Text = totalGross.ToString("F2");
                            }


                            // }
                        }

                    }

                }


            }


            buttonscheck();
        }
        catch (Exception ex)
        {
            ErrorLogger.LogError(ex);
            message("Error while fetching data from database.", true);
        }
    }
    protected void btnreset_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.RawUrl, false);
        Context.ApplicationInstance.CompleteRequest();
    }
    protected void btnsave_Click(object sender, EventArgs e)
    {
        MySqlTransaction _transaction = null;
        try
        {
            //if (StateHelper.roleDesc != "Developers")
            if (StateHelper.isAdmin != "1")
            {
                if (Convert.ToDateTime(StateHelper.workingdate.ToString("MM/dd/yyyy")) != Convert.ToDateTime(LCS.GetEmpCreatedate(txtEmployeeCode.Text.Trim()).ToString("MM/dd/yyyy")))
                {
                    throw new ArgumentException("Employee Entry Date is not matched.");
                }

            }
            using (var con = DAL.GetConnection())
            {
                var chkentry = DAL.ExecuteDataTable(con, CommandType.Text, "select if(exists(select 1 from hr_employeesalarydetails where EMP_NO='" + txtEmployeeCode.Text.Trim() + "' limit 1),1,0);");
                if (chkentry != null)
                {
                    if (chkentry.Rows[0][0].ToString() == "1")
                    {
                        throw new ArgumentException("Record already exist, For increment use Increment Form.");
                    }

                }

                DataRow lastEffectiveFromDate = ValidatePage(con);
                var currentflag = "";
                if (rdbCash.Checked)
                {
                    currentflag = "C";
                }
                else if (rdbchk.Checked)
                {
                    currentflag = "Q";
                }
                else
                {
                    currentflag = "B";
                }





                string _salaryDetCode = LCS.GetID("hr_employeesalarydetails", "Code");
                string _insertQuery = @"INSERT INTO hr_employeesalarydetails 
VALUES
  (
    @Code,
    @Emp_No,
    @SalaryAmount,
    @EffectiveFrom,
    @EffectiveTo,
    @SalaryYear,
    @IncrementAmount,
    @Current_Flag,
    @AmtCash,
    @Comments,
    @CreatedBy,
    @Created_Date,
    @UpdatedBy,
    @Updated_Date
  );";

                if (string.IsNullOrEmpty(txtFixBasicSalary.Text) && Convert.ToDecimal(txtSalaryAmount.Text) >= 40000)
                {



                    var allowncesCodes = con.QueryAsync<EmpAllowncesDetail>(@"SELECT * FROM (SELECT 1 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%HOUSE%' OR SHortName = 'HR') AND `Fix_Amount` = @hRent 
UNION
SELECT 2 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%MEDICAL%' OR SHortName = 'MD') AND `Fix_Amount` = @medical 
UNION
SELECT 3 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%UTILITY%' OR SHortName = 'UT') AND `Fix_Amount` = @utility  
UNION
SELECT 4 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%Entertainment%' OR SHortName = 'ENT') AND `Fix_Amount` =  @entr 
UNION
SELECT 5 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%CONVEYANCE%' OR SHortName = 'CA') AND `Fix_Amount` = @conv 
UNION
SELECT 6 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%COLA%') AND `Fix_Amount` = @cola ) AS xb GROUP BY xb.Id", new { @hRent = txtHouseRent.Text, @medical = txtMedical.Text, @utility = txtUtility.Text }, commandTimeout: int.MaxValue).Result;

                    var dictionary = new Dictionary<int, string> { { 1, "House Rent " + txtHouseRent.Text }, { 2, "Medical " + txtMedical.Text }, { 3, "Utility " + txtUtility.Text } };
                    var ShortName = new Dictionary<int, string> { { 1, "HR" }, { 2, "MD" }, { 3, "UT" } /* , { 4, "ENT"}, { 5, "CN"}, { 6, "COLA"} */ };
                    var glCodes = new Dictionary<int, int> { { 1, 164 }, { 2, 167 }, { 3, 164 } /* , { 4, 263 }, { 5, 306 }, { 6, 164 } */};

                    if (allowncesCodes.ToList().Count == 0)
                    {
                        string QueryinsertAllownces = string.Empty;
                        for (int i = 1; i <= 3; i++)
                        {
                            string val = dictionary.Single(x => x.Key == i).Value;
                            string shtName = ShortName.Single(x => x.Key == i).Value;
                            int glCodeID = glCodes.Single(x => x.Key == i).Value;

                            QueryinsertAllownces += @"SET @CID = (SELECT RIGHT(CONCAT('000000',MAX(Code)+ 1),6) AS Code FROM `hr_allow_ded_details`);
                          INSERT into hr_allow_ded_details Values(@CID,'" + val + "','" + shtName + "','A',0," + Regex.Match(val, @"\d+").Value + ",'M','NIL','Auto Allownce Open','" + StateHelper.userid + "','" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "','" + StateHelper.userid + "','" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "'," + glCodeID + ");";
                        }

                        DAL.ExecuteNonQuery(con, CommandType.Text, QueryinsertAllownces);

                        allowncesCodes = con.QueryAsync<EmpAllowncesDetail>(@"SELECT * FROM (SELECT 1 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%HOUSE%' OR SHortName = 'HR') AND `Fix_Amount` = @hRent 
UNION
SELECT 2 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%MEDICAL%' OR SHortName = 'MD') AND `Fix_Amount` = @medical 
UNION
SELECT 3 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%UTILITY%' OR SHortName = 'UT') AND `Fix_Amount` = @utility  
UNION
SELECT 4 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%Entertainment%' OR SHortName = 'ENT') AND `Fix_Amount` =  @entr 
UNION
SELECT 5 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%CONVEYANCE%' OR SHortName = 'CA') AND `Fix_Amount` = @conv 
UNION
SELECT 6 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%COLA%') AND `Fix_Amount` = @cola ) AS xb GROUP BY xb.Id", new { @hRent = txtHouseRent.Text, @medical = txtMedical.Text, @utility = txtUtility.Text }, commandTimeout: int.MaxValue).Result;

                    }


                    if (allowncesCodes.ToList().Count > 0)
                    {

                        for (int i = 1; i <= 3; i++)
                        {
                            var allownceObj = allowncesCodes.FirstOrDefault(x => x.ID == i);
                            if (allownceObj == null)
                            {
                                string val = dictionary.Single(x => x.Key == i).Value;
                                string shtName = ShortName.Single(x => x.Key == i).Value;
                                int glCodeID = glCodes.Single(x => x.Key == i).Value;

                                string QueryinsertAllowncesSingle = @"SET @CID = (SELECT RIGHT(CONCAT('000000',MAX(Code)+ 1),6) AS Code FROM `hr_allow_ded_details`);
                          INSERT into hr_allow_ded_details Values(@CID,'" + val + "','" + shtName + "','A',0," + Regex.Match(val, @"\d+").Value + ",'M','NIL','Auto Allownce Open','" + StateHelper.userid + "','" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "','" + StateHelper.userid + "','" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "'," + glCodeID + ");";
                                DAL.ExecuteNonQuery(con, CommandType.Text, QueryinsertAllowncesSingle);
                                // throw new ArgumentException(val+" Allownce not Found.Firstly Open Allownce!");
                            }
                            else
                            {
                                _insertQuery += @"
                            SET @CID = (SELECT RIGHT(CONCAT('000000',MAX(Code)+ 1),6) AS Code FROM `hr_employeead_details`);
                            INSERT INTO hr_employeead_details VALUES (@CID,@Emp_No,'" + allownceObj.Code + "',@EffectiveFrom,@EffectiveTo,@SalaryYear,@Current_Flag,'Salary Breakup',b'1'," +
                                "@CreatedBy,@Created_Date,@UpdatedBy,@Updated_Date);";
                            }
                        }


                    }
                    else
                    {
                        throw new ArgumentException("Allownce not Found.Firstly Open Allownce!");
                    }

                }
                else if (string.IsNullOrEmpty(txtFixBasicSalary.Text) && Convert.ToDecimal(txtSalaryAmount.Text) < 40000)
                {



                    var allowncesCodes = con.QueryAsync<EmpAllowncesDetail>(@"SELECT * FROM (SELECT 1 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%HOUSE%' OR SHortName = 'HR') AND `Fix_Amount` = @hRent 
UNION
SELECT 2 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%MEDICAL%' OR SHortName = 'MD') AND `Fix_Amount` = @medical 
UNION
SELECT 3 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%UTILITY%' OR SHortName = 'UT') AND `Fix_Amount` = @utility  
UNION
SELECT 4 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%Entertainment%' OR SHortName = 'ENT') AND `Fix_Amount` =  @entr 
UNION
SELECT 5 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%CONVEYANCE%' OR SHortName = 'CA') AND `Fix_Amount` = @conv 
UNION
SELECT 6 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%COLA%') AND `Fix_Amount` = @cola ) AS xb GROUP BY xb.Id", new { @hRent = txtHouseRent.Text, @medical = txtMedical.Text, @utility = txtUtility.Text }, commandTimeout: int.MaxValue).Result;

                    var dictionary = new Dictionary<int, string> { { 1, "House Rent " + txtHouseRent.Text }, { 2, "Medical " + txtMedical.Text }, { 3, "Utility " + txtUtility.Text } };
                    var ShortName = new Dictionary<int, string> { { 1, "HR" }, { 2, "MD" }, { 3, "UT" } /* , { 4, "ENT"}, { 5, "CN"}, { 6, "COLA"} */ };
                    var glCodes = new Dictionary<int, int> { { 1, 164 }, { 2, 167 }, { 3, 164 } /* , { 4, 263 }, { 5, 306 }, { 6, 164 } */};

                    if (allowncesCodes.ToList().Count == 0)
                    {
                        string QueryinsertAllownces = string.Empty;
                        for (int i = 1; i <= 3; i++)
                        {
                            string val = dictionary.Single(x => x.Key == i).Value;
                            string shtName = ShortName.Single(x => x.Key == i).Value;
                            int glCodeID = glCodes.Single(x => x.Key == i).Value;

                            QueryinsertAllownces += @"SET @CID = (SELECT RIGHT(CONCAT('000000',MAX(Code)+ 1),6) AS Code FROM `hr_allow_ded_details`);
                          INSERT into hr_allow_ded_details Values(@CID,'" + val + "','" + shtName + "','A',0," + Regex.Match(val, @"\d+").Value + ",'M','NIL','Auto Allownce Open','" + StateHelper.userid + "','" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "','" + StateHelper.userid + "','" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "'," + glCodeID + ");";
                        }

                        DAL.ExecuteNonQuery(con, CommandType.Text, QueryinsertAllownces);

                        allowncesCodes = con.QueryAsync<EmpAllowncesDetail>(@"SELECT * FROM (SELECT 1 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%HOUSE%' OR SHortName = 'HR') AND `Fix_Amount` = @hRent 
UNION
SELECT 2 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%MEDICAL%' OR SHortName = 'MD') AND `Fix_Amount` = @medical 
UNION
SELECT 3 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%UTILITY%' OR SHortName = 'UT') AND `Fix_Amount` = @utility  
UNION
SELECT 4 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%Entertainment%' OR SHortName = 'ENT') AND `Fix_Amount` =  @entr 
UNION
SELECT 5 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%CONVEYANCE%' OR SHortName = 'CA') AND `Fix_Amount` = @conv 
UNION
SELECT 6 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%COLA%') AND `Fix_Amount` = @cola ) AS xb GROUP BY xb.Id", new { @hRent = txtHouseRent.Text, @medical = txtMedical.Text, @utility = txtUtility.Text }, commandTimeout: int.MaxValue).Result;

                    }


                    if (allowncesCodes.ToList().Count > 0)
                    {

                        for (int i = 1; i <= 3; i++)
                        {
                            var allownceObj = allowncesCodes.FirstOrDefault(x => x.ID == i);
                            if (allownceObj == null)
                            {
                                string val = dictionary.Single(x => x.Key == i).Value;
                                string shtName = ShortName.Single(x => x.Key == i).Value;
                                int glCodeID = glCodes.Single(x => x.Key == i).Value;

                                string QueryinsertAllowncesSingle = @"SET @CID = (SELECT RIGHT(CONCAT('000000',MAX(Code)+ 1),6) AS Code FROM `hr_allow_ded_details`);
                          INSERT into hr_allow_ded_details Values(@CID,'" + val + "','" + shtName + "','A',0," + Regex.Match(val, @"\d+").Value + ",'M','NIL','Auto Allownce Open','" + StateHelper.userid + "','" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "','" + StateHelper.userid + "','" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "'," + glCodeID + ");";
                                DAL.ExecuteNonQuery(con, CommandType.Text, QueryinsertAllowncesSingle);
                                // throw new ArgumentException(val+" Allownce not Found.Firstly Open Allownce!");
                            }
                            else
                            {
                                _insertQuery += @"
                            SET @CID = (SELECT RIGHT(CONCAT('000000',MAX(Code)+ 1),6) AS Code FROM `hr_employeead_details`);
                            INSERT INTO hr_employeead_details VALUES (@CID,@Emp_No,'" + allownceObj.Code + "',@EffectiveFrom,@EffectiveTo,@SalaryYear,@Current_Flag,'Salary Breakup',b'1'," +
                                "@CreatedBy,@Created_Date,@UpdatedBy,@Updated_Date);";
                            }
                        }


                    }
                    else
                    {
                        throw new ArgumentException("Allownce not Found.Firstly Open Allownce!");
                    }

                }
                string BSalary = string.IsNullOrEmpty(txtbasicsalary.Text.Trim()) ? txtFixBasicSalary.Text.Trim() : txtbasicsalary.Text.Trim();

                List<MySqlParameter> paramaters = new List<MySqlParameter>()
                                        {
                                           new MySqlParameter("@Code",_salaryDetCode),
                                            new MySqlParameter("@Emp_No",txtEmployeeCode.Text.Trim()),
                                            new MySqlParameter("@SalaryAmount", BSalary),
                                            new MySqlParameter("@EffectiveFrom",_effectiveFrom.SelectedDate),
                                            new MySqlParameter("@EffectiveTo", DBNull.Value),
                                            new MySqlParameter("@SalaryYear",_effectiveFrom.SelectedDate.Value.Year),
                                            new MySqlParameter("@IncrementAmount",string.IsNullOrEmpty(txtbasicsalary.Text)?txtFixBasicSalary.Text.Trim():txtbasicsalary.Text.Trim()),
                                            new MySqlParameter("@Current_Flag",currentflag),
                                            new MySqlParameter("@AmtCash",string.IsNullOrEmpty(txtAmountCash.Text)?"0":(object)txtAmountCash.Text.Trim ()),
                                            new MySqlParameter("@Comments",string.IsNullOrEmpty(txtComments.Text)?DBNull.Value:(object)txtComments.Text.Trim()),
                                             new MySqlParameter("@CreatedBy",StateHelper.userid),
                                             new MySqlParameter("@Created_Date",DateTime.Now),
                                             new MySqlParameter("@UpdatedBy",StateHelper.userid),
                                             new MySqlParameter("@Updated_Date",DateTime.Now)

                                        };




                if (lastEffectiveFromDate != null)
                {
                    _insertQuery += "Update hr_employeesalarydetails Set EffectiveTo=@EffectiveFromCurrent where Code=@lastestCode;";
                    paramaters.Add(new MySqlParameter("@lastestCode", lastEffectiveFromDate.Field<string>("Code")));
                    paramaters.Add(new MySqlParameter("@EffectiveFromCurrent", _effectiveFrom.SelectedDate.Value.AddDays(-1)));
                }


                _transaction = con.BeginTransaction();
                int NoOfRowsInserted = DAL.ExecuteNonQuery(con, CommandType.Text, _insertQuery, paramaters.ToArray());

                if (NoOfRowsInserted == -1)
                {
                    throw new ArgumentException("Error while inserting data in the database.");
                }
                _transaction.Commit();
                getdata();
                buttonscheck();
                message("Record Saved Successfully", false);

            }
        }
        catch (ArgumentException ex)
        {

            try
            {
                if (_transaction != null)
                    if (_transaction.Connection != null)
                        if (_transaction.Connection.State == ConnectionState.Open)
                            _transaction.Rollback();
            }
            catch (Exception exx)
            {
                ErrorLogger.LogError(exx);
            }
            message(ex.Message, true);
        }
        catch (MySqlException ex)
        {
            try
            {
                if (_transaction != null)
                    if (_transaction.Connection != null)
                        if (_transaction.Connection.State == ConnectionState.Open)
                            _transaction.Rollback();
            }
            catch (Exception exx)
            {
                ErrorLogger.LogError(exx);
            }
            ErrorLogger.LogError(ex);
            message("Database Error", true);

        }
        catch (Exception ex)
        {
            try
            {
                if (_transaction != null)
                    if (_transaction.Connection != null)
                        if (_transaction.Connection.State == ConnectionState.Open)
                            _transaction.Rollback();
            }
            catch (Exception exx)
            {
                ErrorLogger.LogError(exx);
            }
            ErrorLogger.LogError(ex);
            message("Unknown Error", true);

        }
    }
    #region Custom Functions
    private DataRow ValidatePage(MySqlConnection connection)
    {
        decimal _salary;

        if (decimal.TryParse(txtSalaryAmount.Text, out _salary))
        {
            if (!string.IsNullOrEmpty(txtIncrementAmount.Text))
            {
                decimal _increment;
                decimal compareamount;
                if (decimal.TryParse(txtIncrementAmount.Text, out _increment))
                {
                    if (_increment < _salary)
                    {

                        txtIncrementAmount.Focus();
                        throw new ArgumentException("After Probation must be greater or equal salary amount.");
                    }

                    if (ModeUpdate.Value == "1")
                    {

                        decimal.TryParse(txtGrossSalary.Text, out compareamount);//LCS.GetCurrentSalary(DAL.GetConnection(), txtEmployeeCode.Text.Trim(), StateHelper.workingdate, out test);


                    }
                    else
                    {
                        compareamount = _increment;
                    }

                    if (!string.IsNullOrEmpty(txtAmountCash.Text))
                    {
                        decimal _cashAmount;
                        if (decimal.TryParse(txtAmountCash.Text, out _cashAmount))
                        {
                            if (_cashAmount > compareamount)
                            {
                                txtAmountCash.Focus();
                                throw new ArgumentException("Tax Payable Amount can not be greater than salary amount.");
                            }
                        }
                    }
                }
            }
        }

        List<MySqlParameter> _params = new List<MySqlParameter>(){
         new MySqlParameter("@Emp_No", txtEmployeeCode.Text.Trim())
        };

        string validationQuery = "";

        if (ModeUpdate.Value == "0")
        {
            validationQuery = @"SELECT  Code,`EffectiveFrom`,SalaryAmount,IncrementAmount,AmtCash FROM `hr_employeesalarydetails` WHERE `EMP_NO`=@Emp_No
ORDER BY CODE DESC LIMIT 0,1";
        }
        else
        {


            var validations = LCS.Exists(new List<Tuple<string, string>>(){
                Tuple.Create<string,string>("hr_employeesalarydetails","code=@code and EffectiveTo IS NOT NULL")

        }, connection, new MySqlParameter[] {new MySqlParameter("@code",txtSalaryDetailCode.Text.Trim())

        });

            if (validations.Tables[0].Rows[0][0].ToString().Equals("1", StringComparison.OrdinalIgnoreCase))
            {

                txtComments.Focus();
                throw new ArgumentException("You cannot delete this record.You have to update or delete Employee's current Salary Detail record.");
            }



            //            validationQuery = @"SELECT  Code,`EffectiveFrom`,SalaryAmount,IncrementAmount,AmtCash FROM `hr_employeesalarydetails` WHERE `EMP_NO`=@Emp_No
            //and code<>@code
            //ORDER BY CODE DESC LIMIT 0,1";
            validationQuery = @"SELECT  Code,`EffectiveFrom`,SalaryAmount,IncrementAmount,AmtCash FROM `hr_employeesalarydetails` WHERE `EMP_NO`=@Emp_No
and code<>@code
ORDER BY CODE DESC LIMIT 0,1";
            _params.Add(new MySqlParameter("@code", txtSalaryDetailCode.Text.Trim()));
        }

        var lastEmpSalaryDetail = DAL.ExecuteDataTable(connection, CommandType.Text, validationQuery, _params.ToArray());
        if (lastEmpSalaryDetail != null)
        {
            if (lastEmpSalaryDetail.Rows.Count > 0)
            {


                DateTime? latestTime = null;
                decimal SalaryAmount = 0, IncrementAmount = 0, AmtCash = 0;
                decimal frmSalaryAmount = 0, frmIncrementAmount = 0, frmAmtCash = 0;
                if (lastEmpSalaryDetail != null)
                {
                    if (lastEmpSalaryDetail.Rows.Count > 0)
                    {
                        if (lastEmpSalaryDetail.Rows[0].Field<DateTime>("EffectiveFrom") != null)
                        {
                            latestTime = lastEmpSalaryDetail.Rows[0].Field<Nullable<DateTime>>("EffectiveFrom");
                        }
                        if (lastEmpSalaryDetail.Rows[0]["SalaryAmount"] != DBNull.Value)
                        {
                            SalaryAmount = decimal.Parse(lastEmpSalaryDetail.Rows[0]["SalaryAmount"].ToString());
                        }
                        if (lastEmpSalaryDetail.Rows[0]["IncrementAmount"] != DBNull.Value)
                        {
                            IncrementAmount = decimal.Parse(lastEmpSalaryDetail.Rows[0]["IncrementAmount"].ToString());
                        }
                        if (lastEmpSalaryDetail.Rows[0]["AmtCash"] != DBNull.Value)
                        {
                            AmtCash = decimal.Parse(lastEmpSalaryDetail.Rows[0]["AmtCash"].ToString());
                        }

                        decimal.TryParse(txtSalaryAmount.Text.Trim(), out frmSalaryAmount);
                        decimal.TryParse(txtIncrementAmount.Text.Trim(), out frmIncrementAmount);
                        decimal.TryParse(txtAmountCash.Text.Trim(), out frmAmtCash);

                        if (SalaryAmount == frmSalaryAmount)
                        {
                            if (IncrementAmount == frmIncrementAmount)
                            {
                                if (AmtCash == frmAmtCash)
                                {
                                    throw new ArgumentException(string.Format("This record cannot be inserted. {0}'s last record has same \"Salary Amount\" , \"Increment Amount\" and \"Amount Cash\".", txtEmployeeDescription.Text.Trim()));
                                }
                            }
                        }
                    }
                }
                if (latestTime.HasValue)
                {
                    if (latestTime.HasValue)
                    {
                        if (_effectiveFrom.SelectedDate != latestTime.Value)
                        {
                            txtEffectiveFrom.Focus();
                            throw new ArgumentException(string.Format("Date from should be greater than \"{0}\"", latestTime.Value.AddDays(1).ToString("dd/MM/yyyy")));
                        }
                        if (_effectiveFrom.SelectedDate.Value.AddDays(-1) == latestTime.Value)
                        {
                            txtEffectiveFrom.Focus();
                            throw new ArgumentException(string.Format("There should be at least 2 days difference between \"{0}\" and the date you have selected.", latestTime.Value.ToString("dd/MM/yyyy")));
                        }
                    }
                }

                return lastEmpSalaryDetail.Rows[0];
            }
        }

        return null;

    }
    private DataRow ValidatePageUpdate(MySqlConnection connection)
    {
        decimal _salary;

        if (decimal.TryParse(txtSalaryAmount.Text, out _salary))
        {
            if (!string.IsNullOrEmpty(txtIncrementAmount.Text))
            {
                decimal _increment;
                decimal compareamount;
                if (decimal.TryParse(txtIncrementAmount.Text, out _increment))
                {
                    if (_increment < _salary)
                    {

                        txtIncrementAmount.Focus();
                        throw new ArgumentException("After Probation must be greater or equal salary amount.");
                    }
                    ModeUpdate.Value = "1";
                    if (ModeUpdate.Value == "1")
                    {

                        decimal.TryParse(txtGrossSalary.Text, out compareamount);//LCS.GetCurrentSalary(DAL.GetConnection(), txtEmployeeCode.Text.Trim(), StateHelper.workingdate, out test);


                    }
                    else
                    {
                        compareamount = _increment;
                    }

                    if (!string.IsNullOrEmpty(txtAmountCash.Text))
                    {
                        decimal _cashAmount;
                        if (decimal.TryParse(txtAmountCash.Text, out _cashAmount))
                        {
                            if (_cashAmount > compareamount)
                            {
                                txtAmountCash.Focus();
                                throw new ArgumentException("Tax Payable Amount can not be greater than salary amount.");
                            }
                        }
                    }
                }
            }
        }

        List<MySqlParameter> _params = new List<MySqlParameter>(){
         new MySqlParameter("@Emp_No", txtEmployeeCode.Text.Trim())
        };

        string validationQuery = "";

        if (ModeUpdate.Value == "0")
        {
            validationQuery = @"SELECT  Code,`EffectiveFrom`,SalaryAmount,IncrementAmount,AmtCash FROM `hr_employeesalarydetails` WHERE `EMP_NO`=@Emp_No
ORDER BY CODE DESC LIMIT 0,1";
        }
        else
        {


            var validations = LCS.Exists(new List<Tuple<string, string>>(){
                Tuple.Create<string,string>("hr_employeesalarydetails","code=@code and EffectiveTo IS NOT NULL")

        }, connection, new MySqlParameter[] {new MySqlParameter("@code",txtSalaryDetailCode.Text.Trim())

        });

            if (validations.Tables[0].Rows[0][0].ToString().Equals("1", StringComparison.OrdinalIgnoreCase))
            {

                txtComments.Focus();
                throw new ArgumentException("You cannot delete this record.You have to update or delete Employee's current Salary Detail record.");
            }



            //            validationQuery = @"SELECT  Code,`EffectiveFrom`,SalaryAmount,IncrementAmount,AmtCash FROM `hr_employeesalarydetails` WHERE `EMP_NO`=@Emp_No
            //and code<>@code
            //ORDER BY CODE DESC LIMIT 0,1";
            validationQuery = @"SELECT  Code,`EffectiveFrom`,SalaryAmount,IncrementAmount,AmtCash FROM `hr_employeesalarydetails` WHERE `EMP_NO`=@Emp_No
and code=@code
ORDER BY CODE DESC LIMIT 0,1";
            _params.Add(new MySqlParameter("@code", txtSalaryDetailCode.Text.Trim()));
        }

        var lastEmpSalaryDetail = DAL.ExecuteDataTable(connection, CommandType.Text, validationQuery, _params.ToArray());
        if (lastEmpSalaryDetail != null)
        {
            if (lastEmpSalaryDetail.Rows.Count > 0)
            {


                DateTime? latestTime = null;
                decimal SalaryAmount = 0, IncrementAmount = 0, AmtCash = 0;
                decimal frmSalaryAmount = 0, frmIncrementAmount = 0, frmAmtCash = 0;
                if (lastEmpSalaryDetail != null)
                {
                    if (lastEmpSalaryDetail.Rows.Count > 0)
                    {
                        if (lastEmpSalaryDetail.Rows[0].Field<DateTime>("EffectiveFrom") != null)
                        {
                            latestTime = lastEmpSalaryDetail.Rows[0].Field<Nullable<DateTime>>("EffectiveFrom");
                        }
                        if (lastEmpSalaryDetail.Rows[0]["SalaryAmount"] != DBNull.Value)
                        {
                            SalaryAmount = decimal.Parse(lastEmpSalaryDetail.Rows[0]["SalaryAmount"].ToString());
                        }
                        if (lastEmpSalaryDetail.Rows[0]["IncrementAmount"] != DBNull.Value)
                        {
                            IncrementAmount = decimal.Parse(lastEmpSalaryDetail.Rows[0]["IncrementAmount"].ToString());
                        }
                        if (lastEmpSalaryDetail.Rows[0]["AmtCash"] != DBNull.Value)
                        {
                            AmtCash = decimal.Parse(lastEmpSalaryDetail.Rows[0]["AmtCash"].ToString());
                        }

                        decimal.TryParse(txtSalaryAmount.Text.Trim(), out frmSalaryAmount);
                        decimal.TryParse(txtIncrementAmount.Text.Trim(), out frmIncrementAmount);
                        decimal.TryParse(txtAmountCash.Text.Trim(), out frmAmtCash);

                        if (SalaryAmount == frmSalaryAmount)
                        {
                            if (IncrementAmount == frmIncrementAmount)
                            {
                                if (AmtCash == frmAmtCash)
                                {
                                    throw new ArgumentException(string.Format("This record cannot be inserted. {0}'s last record has same \"Salary Amount\" , \"Increment Amount\" and \"Amount Cash\".", txtEmployeeDescription.Text.Trim()));
                                }
                            }
                        }
                    }
                }
                if (latestTime.HasValue && ModeUpdate.Value == "0")
                {
                    if (latestTime.HasValue)
                    {
                        if (_effectiveFrom.SelectedDate != latestTime.Value)
                        {
                            txtEffectiveFrom.Focus();
                            throw new ArgumentException(string.Format("Date from should be greater than \"{0}\"", latestTime.Value.AddDays(1).ToString("dd/MM/yyyy")));
                        }
                        if (_effectiveFrom.SelectedDate.Value.AddDays(-1) == latestTime.Value)
                        {
                            txtEffectiveFrom.Focus();
                            throw new ArgumentException(string.Format("There should be at least 2 days difference between \"{0}\" and the date you have selected.", latestTime.Value.ToString("dd/MM/yyyy")));
                        }
                    }
                }

                return lastEmpSalaryDetail.Rows[0];
            }
        }

        return null;

    }
    #endregion
    private DataRow ValidatePageForDelete(MySqlConnection _Connection)
    {

        string validationQuery = @"SELECT  Code,`EffectiveFrom` FROM `hr_employeesalarydetails` WHERE `EMP_NO`=@Emp_No and code<>@code 
ORDER BY CODE DESC LIMIT 0,1";
        var lastEffectiveFromDate = DAL.ExecuteDataTable(_Connection, CommandType.Text, validationQuery, new MySqlParameter("@Emp_No", txtEmployeeCode.Text.Trim()), new MySqlParameter("@code", txtSalaryDetailCode.Text.Trim()));

        if (lastEffectiveFromDate != null)
        {
            if (lastEffectiveFromDate.Rows.Count > 0)
            {
                if (_effectiveFrom.SelectedDate <= Convert.ToDateTime(lastEffectiveFromDate.Rows[0]["EffectiveFrom"]))
                {
                    throw new ArgumentException("Effective from date should be greater to the last effecive from date for the same employee.");
                }

                return lastEffectiveFromDate.Rows[0];
            }
        }

        return null;
    }
    protected void btnupdate_Click(object sender, EventArgs e)
    {
        if (new List<string> { "135", "125", "163" }.Contains(StateHelper.userid))
        {
            MySqlTransaction _transaction = null;
            try
            {
                var currentflag = "";
                if (rdbCash.Checked)
                {
                    currentflag = "C";
                }
                else if (rdbchk.Checked)
                {
                    currentflag = "Q";
                }
                else
                {
                    currentflag = "B";
                }

                if (chkPaymentMode.Checked)
                {
                    using (var _connection = DAL.GetConnection())
                    {

                        List<MySqlParameter> paramaters = new List<MySqlParameter>
                        {
                                            new MySqlParameter("@Code",txtSalaryDetailCode.Text.Trim()),
                                            new MySqlParameter("@Emp_No",txtEmployeeCode.Text.Trim()),
                                            new MySqlParameter("@Current_Flag",currentflag),
                                            new MySqlParameter("@UpdatedBy",StateHelper.userid),
                                            new MySqlParameter("@Updated_Date",DateTime.Now)
                        };

                        int noOfRowsUpdated = DAL.ExecuteNonQuery(_connection, CommandType.Text, "UPDATE hr_employeesalarydetails SET  Current_Flag = @Current_Flag, UpdatedBy = @UpdatedBy, Updated_Date = @Updated_Date WHERE Code = @Code ; ", paramaters.ToArray());

                        if (noOfRowsUpdated == -1)
                        {
                            throw new ArgumentException("Error while updating data in the database");
                        }

                        getdata();
                        buttonscheck();
                        message("Record updated Successfully", false);

                    }
                }
                else
                {

                    string _sqlQuery = @"  

                    SET @salAmt = " + Convert.ToDecimal(string.IsNullOrEmpty(txtbasicsalary.Text) ? txtFixBasicSalary.Text : txtbasicsalary.Text) + " - ((SELECT IFNULL(SUM(IFNULL( inc.Amount,0)),0)  FROM hr_increment inc " +
         " WHERE TRIM(inc.ID)='" + txtEmployeeCode.Text + "' AND fromDate<=NOW() AND inc.Type='I')- (SELECT IFNULL(SUM(IFNULL( inc.Amount,0)),0)  FROM hr_increment inc " +
         " WHERE TRIM(inc.ID)= '" + txtEmployeeCode.Text + "' AND fromDate<=NOW() AND inc.Type='D')); " +
        "UPDATE hr_employeesalarydetails SET SalaryAmount=@salAmt, EffectiveFrom=@EffectiveFrom,  IncrementAmount= @salAmt, Current_Flag = @Current_Flag,AmtCash = @AmtCash,Comments = @Comments,   UpdatedBy = @UpdatedBy,Updated_Date = @Updated_Date WHERE Code = @Code ;";

                    //                    string _sqlQuery = @"
                    //SET @salAmt = " + Convert.ToDecimal(string.IsNullOrEmpty(txtbasicsalary.Text) ? txtFixBasicSalary.Text : txtbasicsalary.Text).ToString("0.00") + @";
                    //UPDATE hr_employeesalarydetails 
                    //SET 
                    //    SalaryAmount = @salAmt, 
                    //    EffectiveFrom = @EffectiveFrom, 
                    //    IncrementAmount = @salAmt, 
                    //    Current_Flag = @Current_Flag, 
                    //    AmtCash = @AmtCash, 
                    //    Comments = @Comments, 
                    //    UpdatedBy = @UpdatedBy, 
                    //    Updated_Date = @Updated_Date 
                    //WHERE 
                    //    Code = @Code;";


                    using (var _connection = DAL.GetConnection())
                    {



                        if (string.IsNullOrEmpty(txtFixBasicSalary.Text) && Convert.ToDecimal(txtSalaryAmount.Text) >= 40000)
                        {
                            decimal hR = !string.IsNullOrEmpty(txtHouseRent.Text) ? Math.Round(Convert.ToDecimal(txtHouseRent.Text)) : Convert.ToDecimal(txtHouseRent.Text);
                            decimal med = !string.IsNullOrEmpty(txtMedical.Text) ? Math.Round(Convert.ToDecimal(txtMedical.Text)) : Convert.ToDecimal(txtMedical.Text);
                            decimal utility = !string.IsNullOrEmpty(txtUtility.Text) ? Math.Round(Convert.ToDecimal(txtUtility.Text)) : Convert.ToDecimal(txtUtility.Text);
                            //decimal ent = !string.IsNullOrEmpty(txtEntertainment.Text) ? Math.Round(Convert.ToDecimal(txtEntertainment.Text)) : Convert.ToDecimal(txtEntertainment.Text);
                            //decimal conv = !string.IsNullOrEmpty(txtConveyance.Text) ? Math.Round(Convert.ToDecimal(txtConveyance.Text)) : Convert.ToDecimal(txtConveyance.Text);
                            //decimal cola = !string.IsNullOrEmpty(txtCOLA.Text) ? Math.Round(Convert.ToDecimal(txtCOLA.Text)) : Convert.ToDecimal(txtCOLA.Text);

                            var allowncesCodes = _connection.QueryAsync<EmpAllowncesDetail>(@"SELECT * FROM (SELECT 1 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%HOUSE%' OR SHortName = 'HR') AND `Fix_Amount` = @hRent 
UNION
SELECT 2 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%MEDICAL%' OR SHortName = 'MD') AND `Fix_Amount` = @medical 
UNION
SELECT 3 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%UTILITY%' OR SHortName = 'UT') AND `Fix_Amount` = @utility  
UNION
SELECT 4 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%Entertainment%' OR SHortName = 'ENT') AND `Fix_Amount` =  @entr 
UNION
SELECT 5 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%CONVEYANCE%' OR SHortName = 'CA') AND `Fix_Amount` = @conv 
UNION
SELECT 6 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%COLA%') AND `Fix_Amount` = @cola ) AS xb GROUP BY xb.Id", new { @hRent = hR, @medical = med, @utility = utility }, commandTimeout: int.MaxValue).Result;


                            var dictionary = new Dictionary<int, string> { { 1, "House Rent " + hR }, { 2, "Medical " + med }, { 3, "Utility " + utility } };
                            var ShortName = new Dictionary<int, string> { { 1, "HR" }, { 2, "MD" }, { 3, "UT" } /*, { 4, "ENT" }, { 5, "CN" }, { 6, "COLA" } */ };
                            var glCodes = new Dictionary<int, int> { { 1, 164 }, { 2, 167 }, { 3, 164 } /* , { 4, 263 }, { 5, 306 }, { 6, 164 } */ };

                            if (allowncesCodes.ToList().Count == 0)
                            {
                                string QueryinsertAllownces = string.Empty;
                                for (int i = 1; i <= 3; i++)
                                {
                                    string val = dictionary.Single(x => x.Key == i).Value;
                                    string shtName = ShortName.Single(x => x.Key == i).Value;
                                    int glCodeID = glCodes.Single(x => x.Key == i).Value;

                                    QueryinsertAllownces += @"SET @CID = (SELECT RIGHT(CONCAT('000000',MAX(Code)+ 1),6) AS Code FROM `hr_allow_ded_details`);
                          Insert into hr_allow_ded_details Values(@CID,'" + val + "','" + shtName + "','A',0," + Regex.Match(val, @"\d+").Value + ",'M','NIL','Fix Allownced','" + StateHelper.userid + "','" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "','" + StateHelper.userid + "','" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "'," + glCodeID + ");";
                                }

                                DAL.ExecuteNonQuery(_connection, CommandType.Text, QueryinsertAllownces);


                                var abc = _connection.QueryAsync<EmpAllowncesDetail>(@"SELECT * FROM (
SELECT 1 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%HOUSE%' OR SHortName = 'HR') AND `Fix_Amount` = @hRent 
UNION
SELECT 2 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%MEDICAL%' OR SHortName = 'MD') AND `Fix_Amount` = @medical 
UNION
SELECT 3 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%UTILITY%' OR SHortName = 'UT') AND `Fix_Amount` = @utility  
UNION
SELECT 4 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%Entertainment%' OR SHortName = 'ENT') AND `Fix_Amount` =  @entr 
UNION
SELECT 5 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%CONVEYANCE%' OR SHortName = 'CA') AND `Fix_Amount` = @conv 
UNION
SELECT 6 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%COLA%') AND `Fix_Amount` = @cola ) AS xb GROUP BY xb.Id", new { @hRent = txtHouseRent.Text, @medical = txtMedical.Text, @utility = txtUtility.Text }, commandTimeout: int.MaxValue).Result;


                                allowncesCodes = abc;

                            }
                            DateTime now = DateTime.Now;
                            int effectiveToMonth = now.Month == 1 ? 12 : now.Month - 1;
                            int effectiveToYear = now.Month == 1 ? now.Year - 1 : now.Year;
                            DateTime allowanceFromToDate = new DateTime(effectiveToYear, effectiveToMonth, 26);
                            DateTime allowanceEffetiveDate = new DateTime(effectiveToYear, effectiveToMonth, 25);
                            string allowanceFromToStr = allowanceEffetiveDate.ToString("yyyy-MM-dd");
                            string allowanceEffectiveToStr = allowanceFromToDate.ToString("yyyy-MM-dd");


                            if (allowncesCodes.ToList().Count > 0)
                            {

                                string _insertQuery = string.Empty;
                                //_insertQuery = @"UPDATE hr_employeead_details SET `EffectiveTo` = NOW() WHERE Emp_no = '" + txtEmployeeCode.Text.ToString() + "' AND `EffectiveTo` IS NULL  and AD_CODE NOT IN (000061,007234,008083,008143,009177,009178,009421,011934);";
                                _insertQuery = @"UPDATE hr_employeead_details SET `EffectiveTo` = '" + allowanceFromToStr + "'  WHERE Emp_no = '" + txtEmployeeCode.Text.ToString() + "' AND `EffectiveTo` IS NULL  and AD_CODE NOT IN (000061, 011934, 008083, 008143, 007234, 009177, 009178, 009421, 013147, 013148, 013149, 013150, 013151);";

                                for (int i = 1; i <= 3; i++)
                                {
                                    var allownceObj = allowncesCodes.FirstOrDefault(x => x.ID == i);
                                    if (allownceObj == null)
                                    {
                                        string val = dictionary.Single(x => x.Key == i).Value;
                                        string shtName = ShortName.Single(x => x.Key == i).Value;
                                        int glCodeID = glCodes.Single(x => x.Key == i).Value;

                                        string QueryinsertAllowncesSingle = @"SET @CID = (SELECT RIGHT(CONCAT('000000',MAX(Code)+ 1),6) AS Code FROM `hr_allow_ded_details`);
                              Insert into hr_allow_ded_details Values(@CID,'" + val + "','" + shtName + "','A',0," + Regex.Match(val, @"\d+").Value + ",'M','NIL','Fixed Allownce','" + StateHelper.userid + "','" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "','" + StateHelper.userid + "','" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "'," + glCodeID + ");";


                                        DAL.ExecuteNonQuery(_connection, CommandType.Text, QueryinsertAllowncesSingle);
                                        // throw new ArgumentException(val+" Allownce not Found.Firstly Open Allownce!");
                                    }
                                    _insertQuery += @"
                                   SET @CID = (SELECT RIGHT(CONCAT('000000',MAX(Code)+ 1),6) AS Code FROM `hr_employeead_details`);
                                      INSERT INTO hr_employeead_details 
                                        VALUES(@CID, '" + txtEmployeeCode.Text + @"', '" + allownceObj.Code + @"', 
                                       '" + allowanceEffectiveToStr + @"', NULL, " + _effectiveFrom.SelectedDate.Value.Year + @", NULL, 
                                        'Salary Breakup', b'1', '" + StateHelper.userid + @"', NOW(), '" + StateHelper.userid + @"', NOW());";
                                }

                                DAL.ExecuteNonQuery(_connection, CommandType.Text, _insertQuery);

                            }

                        }

                        //else if (!string.IsNullOrEmpty(txtFixBasicSalary.Text) && string.IsNullOrEmpty(txtSalaryAmount.Text))
                        //{
                        //if (Convert.ToDecimal(txtFixBasicSalary.Text) < 40000)
                        //{
                        //    string _insertQuery = string.Empty;
                        //    //_insertQuery = "UPDATE hr_employeead_details SET `EffectiveTo` = NOW() WHERE Emp_no = '" + txtEmployeeCode.Text.ToString() + "' AND `EffectiveTo` IS NULL AND IsFixedAllownce = 1;";
                        //    _insertQuery = "UPDATE hr_employeead_details SET `IsFixedAllownce` = 1;WHERE Emp_no = '" + txtEmployeeCode.Text.ToString();
                        //    DAL.ExecuteNonQuery(_connection, CommandType.Text, _insertQuery);

                        //}
                        if (string.IsNullOrEmpty(txtFixBasicSalary.Text) && Convert.ToDecimal(txtSalaryAmount.Text) < 40000)
                        {
                            decimal hR = !string.IsNullOrEmpty(txtHouseRent.Text) ? Math.Round(Convert.ToDecimal(txtHouseRent.Text)) : Convert.ToDecimal(txtHouseRent.Text);
                            decimal med = !string.IsNullOrEmpty(txtMedical.Text) ? Math.Round(Convert.ToDecimal(txtMedical.Text)) : Convert.ToDecimal(txtMedical.Text);
                            decimal utility = !string.IsNullOrEmpty(txtUtility.Text) ? Math.Round(Convert.ToDecimal(txtUtility.Text)) : Convert.ToDecimal(txtUtility.Text);
                            //decimal ent = !string.IsNullOrEmpty(txtEntertainment.Text) ? Math.Round(Convert.ToDecimal(txtEntertainment.Text)) : Convert.ToDecimal(txtEntertainment.Text);
                            //decimal conv = !string.IsNullOrEmpty(txtConveyance.Text) ? Math.Round(Convert.ToDecimal(txtConveyance.Text)) : Convert.ToDecimal(txtConveyance.Text);
                            //decimal cola = !string.IsNullOrEmpty(txtCOLA.Text) ? Math.Round(Convert.ToDecimal(txtCOLA.Text)) : Convert.ToDecimal(txtCOLA.Text);

                            var allowncesCodes = _connection.QueryAsync<EmpAllowncesDetail>(@"SELECT * FROM (SELECT 1 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%HOUSE%' OR SHortName = 'HR') AND `Fix_Amount` = @hRent 
UNION
SELECT 2 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%MEDICAL%' OR SHortName = 'MD') AND `Fix_Amount` = @medical 
UNION
SELECT 3 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%UTILITY%' OR SHortName = 'UT') AND `Fix_Amount` = @utility  
UNION
SELECT 4 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%Entertainment%' OR SHortName = 'ENT') AND `Fix_Amount` =  @entr 
UNION
SELECT 5 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%CONVEYANCE%' OR SHortName = 'CA') AND `Fix_Amount` = @conv 
UNION
SELECT 6 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%COLA%') AND `Fix_Amount` = @cola ) AS xb GROUP BY xb.Id", new { @hRent = hR, @medical = med, @utility = utility }, commandTimeout: int.MaxValue).Result;


                            var dictionary = new Dictionary<int, string> { { 1, "House Rent " + hR }, { 2, "Medical " + med }, { 3, "Utility " + utility } };
                            var ShortName = new Dictionary<int, string> { { 1, "HR" }, { 2, "MD" }, { 3, "UT" } /*, { 4, "ENT" }, { 5, "CN" }, { 6, "COLA" } */ };
                            var glCodes = new Dictionary<int, int> { { 1, 164 }, { 2, 167 }, { 3, 164 } /* , { 4, 263 }, { 5, 306 }, { 6, 164 } */ };

                            if (allowncesCodes.ToList().Count == 0)
                            {
                                string QueryinsertAllownces = string.Empty;
                                for (int i = 1; i <= 3; i++)
                                {
                                    string val = dictionary.Single(x => x.Key == i).Value;
                                    string shtName = ShortName.Single(x => x.Key == i).Value;
                                    int glCodeID = glCodes.Single(x => x.Key == i).Value;

                                    QueryinsertAllownces += @"SET @CID = (SELECT RIGHT(CONCAT('000000',MAX(Code)+ 1),6) AS Code FROM `hr_allow_ded_details`);
                          Insert into hr_allow_ded_details Values(@CID,'" + val + "','" + shtName + "','A',0," + Regex.Match(val, @"\d+").Value + ",'M','NIL','Fix Allownced','" + StateHelper.userid + "','" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "','" + StateHelper.userid + "','" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "'," + glCodeID + ");";
                                }

                                DAL.ExecuteNonQuery(_connection, CommandType.Text, QueryinsertAllownces);


                                var abc = _connection.QueryAsync<EmpAllowncesDetail>(@"SELECT * FROM (
SELECT 1 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%HOUSE%' OR SHortName = 'HR') AND `Fix_Amount` = @hRent 
UNION
SELECT 2 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%MEDICAL%' OR SHortName = 'MD') AND `Fix_Amount` = @medical 
UNION
SELECT 3 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%UTILITY%' OR SHortName = 'UT') AND `Fix_Amount` = @utility  
UNION
SELECT 4 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%Entertainment%' OR SHortName = 'ENT') AND `Fix_Amount` =  @entr 
UNION
SELECT 5 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%CONVEYANCE%' OR SHortName = 'CA') AND `Fix_Amount` = @conv 
UNION
SELECT 6 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%COLA%') AND `Fix_Amount` = @cola ) AS xb GROUP BY xb.Id", new { @hRent = txtHouseRent.Text, @medical = txtMedical.Text, @utility = txtUtility.Text }, commandTimeout: int.MaxValue).Result;


                                allowncesCodes = abc;

                            }

                            DateTime now = DateTime.Now;
                            int effectiveToMonth = now.Month == 1 ? 12 : now.Month - 1;
                            int effectiveToYear = now.Month == 1 ? now.Year - 1 : now.Year;
                            DateTime allowanceFromToDate = new DateTime(effectiveToYear, effectiveToMonth, 26);
                            DateTime allowanceEffetiveDate = new DateTime(effectiveToYear, effectiveToMonth, 25);
                            string allowanceFromToStr = allowanceEffetiveDate.ToString("yyyy-MM-dd");
                            string allowanceEffectiveToStr = allowanceFromToDate.ToString("yyyy-MM-dd");
                            if (allowncesCodes.ToList().Count > 0)
                            {
                                // New Allowence list which is not closed 000061, 011934, 008083, 008143, 007234, 009177, 009178, 009421, 013147, 013148, 013149, 013150, 013151
                                // and old Allowence which is implement before New Allowence list in the query 000061,007234,008083,008143,009177,009178,009421,011934
                                string _insertQuery = string.Empty;
                                _insertQuery = @"UPDATE hr_employeead_details SET `EffectiveTo` = '" + allowanceFromToStr + "'  WHERE Emp_no = '" + txtEmployeeCode.Text.ToString() + "' AND `EffectiveTo` IS NULL  and AD_CODE NOT IN (000061, 011934, 008083, 008143, 007234, 009177, 009178, 009421, 013147, 013148, 013149, 013150, 013151);";

                                for (int i = 1; i <= 3; i++)
                                {
                                    var allownceObj = allowncesCodes.FirstOrDefault(x => x.ID == i);
                                    if (allownceObj == null)
                                    {
                                        string val = dictionary.Single(x => x.Key == i).Value;
                                        string shtName = ShortName.Single(x => x.Key == i).Value;
                                        int glCodeID = glCodes.Single(x => x.Key == i).Value;

                                        string QueryinsertAllowncesSingle = @"SET @CID = (SELECT RIGHT(CONCAT('000000',MAX(Code)+ 1),6) AS Code FROM `hr_allow_ded_details`);
                              Insert into hr_allow_ded_details Values(@CID,'" + val + "','" + shtName + "','A',0," + Regex.Match(val, @"\d+").Value + ",'M','NIL','Fixed Allownce','" + StateHelper.userid + "','" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "','" + StateHelper.userid + "','" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "'," + glCodeID + ");";


                                        DAL.ExecuteNonQuery(_connection, CommandType.Text, QueryinsertAllowncesSingle);
                                        // throw new ArgumentException(val+" Allownce not Found.Firstly Open Allownce!");
                                    }
                                    //            _insertQuery += @"
                                    //SET @CID = (SELECT RIGHT(CONCAT('000000',MAX(Code)+ 1),6) AS Code FROM `hr_employeead_details`);
                                    //INSERT INTO hr_employeead_details VALUES (@CID,'" + txtEmployeeCode.Text + "','" + allownceObj.Code + "',Now(),NULL," + _effectiveFrom.SelectedDate.Value.Year + ",NULL,'Salary Breakup',b'1','" + StateHelper.userid + "',Now(),'" + StateHelper.userid + "',Now());";

                                    //        }

                                    _insertQuery += @"
SET @CID = (SELECT RIGHT(CONCAT('000000',MAX(Code)+ 1),6) AS Code FROM `hr_employeead_details`);
INSERT INTO hr_employeead_details 
VALUES(@CID, '" + txtEmployeeCode.Text + @"', '" + allownceObj.Code + @"', 
'" + allowanceEffectiveToStr + @"', NULL, " + _effectiveFrom.SelectedDate.Value.Year + @", NULL, 
'Salary Breakup', b'1', '" + StateHelper.userid + @"', NOW(), '" + StateHelper.userid + @"', NOW());";
                                }

                                DAL.ExecuteNonQuery(_connection, CommandType.Text, _insertQuery);

                            }

                        }


                        DataRow lastEffectiveFromDate = ValidatePageUpdate(_connection);

                        List<MySqlParameter> paramaters = new List<MySqlParameter>
                        {
                                            new MySqlParameter("@Code",txtSalaryDetailCode.Text.Trim()),
                                            new MySqlParameter("@Emp_No",txtEmployeeCode.Text.Trim()),
                                            new MySqlParameter("@SalaryAmount",txtSalaryAmount.Text.Trim()),
                                            new MySqlParameter("@EffectiveFrom",_effectiveFrom.SelectedDate),
                                            new MySqlParameter("@IncrementAmount",string.IsNullOrEmpty(txtIncrementAmount.Text)?DBNull.Value:(object)txtIncrementAmount.Text.Trim()),
                                            new MySqlParameter("@Current_Flag",currentflag),
                                            new MySqlParameter("@AmtCash",string.IsNullOrEmpty(txtAmountCash.Text)?"0":(object)txtAmountCash.Text.Trim ()),
                                            new MySqlParameter("@Comments",string.IsNullOrEmpty(txtComments.Text)?DBNull.Value:(object)txtComments.Text.Trim()),
                                            new MySqlParameter("@CreatedBy",StateHelper.userid),
                                            new MySqlParameter("@Created_Date",DateTime.Now),
                                            new MySqlParameter("@UpdatedBy",StateHelper.userid),
                                            new MySqlParameter("@Updated_Date",DateTime.Now)
                        };



                        ModeUpdate.Value = "1";
                        if (lastEffectiveFromDate != null && ModeUpdate.Value == "0")
                        {
                            _sqlQuery += "Update hr_employeesalarydetails Set EffectiveTo=@EffectiveFromCurrent where Code=@lastestCode;";
                            paramaters.Add(new MySqlParameter("@lastestCode", lastEffectiveFromDate.Field<string>("Code")));
                            paramaters.Add(new MySqlParameter("@EffectiveFromCurrent", _effectiveFrom.SelectedDate.Value.AddDays(-1)));
                        }

                        _transaction = _connection.BeginTransaction();

                        /* Recording Changes before update */

                        var _params = new MySqlParameter[] {
                    new MySqlParameter("@Code",txtSalaryDetailCode.Text.Trim()),
                    new MySqlParameter("@Emp_No",txtEmployeeCode.Text.Trim())
                };

                        LCS.AuditChanges(_connection, "hr_employeesalarydetails", "U", _params);
                        int noOfRowsUpdated = DAL.ExecuteNonQuery(_connection, CommandType.Text, _sqlQuery, paramaters.ToArray());

                        if (noOfRowsUpdated == -1)
                        {
                            throw new ArgumentException("Error while updating data in the database");
                        }
                        _transaction.Commit();
                        getdata();
                        buttonscheck();
                        message("Record updated Successfully", false);

                    }

                }
            }
            catch (ArgumentException ex)
            {

                try
                {
                    if (_transaction != null)
                        if (_transaction.Connection != null)
                            if (_transaction.Connection.State == ConnectionState.Open)
                                _transaction.Rollback();
                }
                catch (Exception exx)
                {
                    ErrorLogger.LogError(exx);
                }

                message(ex.Message, true);
            }
            catch (MySqlException ex)
            {
                try
                {
                    if (_transaction != null)
                        if (_transaction.Connection != null)
                            if (_transaction.Connection.State == ConnectionState.Open)
                                _transaction.Rollback();
                }
                catch (Exception exx)
                {
                    ErrorLogger.LogError(exx);
                }
                ErrorLogger.LogError(ex);
                message("Database Error", true);

            }
            catch (Exception ex)
            {
                try
                {
                    if (_transaction != null)
                        if (_transaction.Connection != null)
                            if (_transaction.Connection.State == ConnectionState.Open)
                                _transaction.Rollback();
                }
                catch (Exception exx)
                {
                    ErrorLogger.LogError(exx);
                }
                ErrorLogger.LogError(ex);
                message("Unknown Error", true);

            }
        }
        else
        {

            message("You are not a authorized person modify this record.", true);
        }
    }

    protected void btndelete_Click(object sender, EventArgs e)
    {
        MySqlTransaction _transaction = null;
        try
        {
            using (var _connection = DAL.GetConnection())
            {
                /* Checking for last  record for updation*/
                DataRow lastEffectiveFromDate = ValidatePage(_connection);

                string deleteQuery = @"DELETE FROM hr_employeesalarydetails WHERE Code = @Code;
Delete From hr_employeead_details Where EffectiveTo Is NULL And Emp_no = '" + txtEmployeeCode.Text + "';";

                List<MySqlParameter> paramaters = new List<MySqlParameter>
                        {
                          new MySqlParameter("@Code",txtSalaryDetailCode.Text.Trim())
                        };


                if (LCS.CheckReferences("hr_employeesalarydetails", new Dictionary<string, object> { { "Code", txtSalaryDetailCode.Text.Trim() } }))
                {
                    throw new ArgumentException("Cannot delete selected record.");
                }

                if (lastEffectiveFromDate != null)
                {
                    deleteQuery += "Update hr_employeesalarydetails Set EffectiveTo=@EffectiveFromCurrent where Code=@lastestCode;";
                    paramaters.Add(new MySqlParameter("@lastestCode", lastEffectiveFromDate[0].ToString()));
                    paramaters.Add(new MySqlParameter("@EffectiveFromCurrent", DBNull.Value));
                }

                _transaction = _connection.BeginTransaction();

                /* Recording Changes before delete */

                var _params = new MySqlParameter[] {
                    new MySqlParameter("@Code",txtSalaryDetailCode.Text.Trim()),
                    new MySqlParameter("@Emp_No",txtEmployeeCode.Text.Trim())
                };

                LCS.AuditChanges(_connection, "hr_employeesalarydetails", "D", _params);
                int noOfRowsDeleted = DAL.ExecuteNonQuery(_connection, CommandType.Text, deleteQuery, paramaters.ToArray());

                if (noOfRowsDeleted == -1)
                {
                    throw new ArgumentException("Error while deleting data in the database");
                }
                _transaction.Commit();
                getdata();
                buttonscheck();
                message("Record deleted successfully", false);
            }
        }
        catch (ArgumentException ex)
        {

            try
            {
                if (_transaction != null)
                    if (_transaction.Connection != null)
                        if (_transaction.Connection.State == ConnectionState.Open)
                            _transaction.Rollback();
            }
            catch (Exception exx)
            {
                ErrorLogger.LogError(exx);
            }


            message(ex.Message, true);
        }
        catch (MySqlException ex)
        {
            try
            {
                if (_transaction != null)
                    if (_transaction.Connection != null)
                        if (_transaction.Connection.State == ConnectionState.Open)
                            _transaction.Rollback();
            }
            catch (Exception exx)
            {
                ErrorLogger.LogError(exx);
            }
            ErrorLogger.LogError(ex);
            message("Database Error", true);

        }
        catch (Exception ex)
        {
            try
            {
                if (_transaction != null)
                    if (_transaction.Connection != null)
                        if (_transaction.Connection.State == ConnectionState.Open)
                            _transaction.Rollback();
            }
            catch (Exception exx)
            {
                ErrorLogger.LogError(exx);
            }
            ErrorLogger.LogError(ex);
            message("Unknown Error", true);

        }

    }

    protected void dg1_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            if (Session[page_id] != null)
            {
                DataTable _dataTable = (DataTable)Session[page_id];
                if (_dataTable != null)
                {
                    if (_dataTable.Rows.Count > 0)
                    {
                        dg1.PageIndex = e.NewPageIndex;
                        dg1.DataSource = _dataTable;
                        dg1.DataBind();
                    }
                }
            }
        }
        catch (Exception ex)
        {

            ErrorLogger.LogError(ex);
            message("Unknown Error", true);
        }

    }

    protected void dg1_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        //if (e.Row.RowType == DataControlRowType.DataRow)
        //{

        //    Label fromDate = (Label)e.Row.FindControl("lblEffectiveFrom");
        //    Label toDate = (Label)e.Row.FindControl("lblEffectiveTo");


        //    if (fromDate != null)
        //    {
        //        if (!string.IsNullOrEmpty(fromDate.Text))
        //        {
        //            fromDate.Text = DateTime.Parse(fromDate.Text.Trim()).ToString("dd/MM/yyyy");

        //        }
        //    }
        //    if (toDate != null)
        //    {
        //        if (!string.IsNullOrEmpty(toDate.Text))
        //        {

        //            toDate.Text = DateTime.Parse(toDate.Text.Trim()).ToString("dd/MM/yyyy");
        //        }
        //    }

        //}
    }
    protected void rdbCash_CheckedChanged(object sender, EventArgs e)
    {
        try
        {
            if (rdbCash.Checked)
            {
                txtAmountCash.Enabled = false;
                RFVTPA.Enabled = false;
                txtAmountCash.Text = "0";
                rdbBank.Checked = false;
                rdbchk.Checked = false;
                rdbCash.Checked = true;
                banktax.Visible = false;

            }
            else
            {
                if (rdbBank.Checked)
                {
                    rdbBank.Checked = true;
                    rdbchk.Checked = false;
                }
                else
                {
                    rdbchk.Checked = true;
                    rdbBank.Checked = false;
                }
                txtAmountCash.Enabled = true;
                RFVTPA.Enabled = true;
                txtAmountCash.Text = "0";
                rdbCash.Checked = false;
                banktax.Visible = true;
            }


        }
        catch (Exception ex)
        {

            ErrorLogger.LogError(ex);
            message("Unknown Error", true);
        }

    }


    protected void btnClearSearch_Click(object sender, EventArgs e)
    {
        try
        {
            getdata();
            txtsearch.Clear();
            ddlsearch.SelectedIndex = 0;
            ModeUpdate.Value = "0";
            buttonscheck();
        }
        catch (Exception ex)
        {
            ErrorLogger.LogError(ex);
        }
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


        return 0m;
    }

    public decimal SalaryAdjustmentExtraFixed(int empno)
    {
        decimal station = 0m;

        using (var _connection = DAL.GetConnection())
        {

            string query = @"
        SELECT COALESCE(SUM(a.Amount), 0) 
        FROM hr_employee_extras_fixed a
        WHERE a.Emp_no = @EmpNo
          AND a.Extra_TypeID = 33 
          AND a.ToDate IS NULL";


            var parameters = new[]
            {
            new MySqlParameter("@EmpNo", SqlDbType.Int) { Value = empno.ToString("00000000000000") }
        };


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

            var parameters = new[]
            {
            new MySqlParameter("@EmpNo", SqlDbType.Int) { Value = empno }
        };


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

        //decimal basicSalary = CurrentBasicSalary(empno);
        //decimal adjustment = SalaryAdjustmentExtraFixed(empno);

        decimal totalSalary;
        decimal totalfixedgross = TotalFixedGross(empno);
        if (totalfixedgross >= 40000)
        {
            totalSalary = totalfixedgross * 65 / 100;
        }

        else
        {
            totalSalary = totalfixedgross * 80 / 100;

        }


        return totalSalary;
    }


    /// <summary>
    /// Executes a MySQL function and returns its value.

    /// </summary>
    protected void btncalculate_Click(object sender, EventArgs e)
    {
        if (Session["UploadedEmpNos"] == null)
        {
            lblMessage.Text = "Please upload an Excel file with Emp_Nos first.";
            lblMessage.ForeColor = System.Drawing.Color.Red;
            return;
        }

        List<string> employeeNumbers = (List<string>)Session["UploadedEmpNos"];

        using (var connection = DAL.GetConnection())
        {
            foreach (var emp in employeeNumbers)
            {
                string empNo = emp;

                if (empNo.Length <= 5)
                {
                    empNo = empNo.PadLeft(9 + empNo.Length, '0');
                }
                var totalExtraAmount = GetTotalExtraAmount(connection, empNo);

                var otherFixedExtras = GetFunctionValue(connection, "GetOtherFixedExtras", empNo);
                var salaryAdjustmentExtraFixed = GetFunctionValue(connection, "SalaryAdjustmentExtraFixed", empNo);
                var totalFixedGross = GetFunctionValue(connection, "TotalFixedGross", empNo);
                var newBasicSalary = GetFunctionValue(connection, "NewBasicSalary", empNo, "NOW()");
                var fixGrossSalary = GetFunctionValue(connection, "FixGrossSalary", empNo);
                var currentSalary = GetFunctionValue(connection, "GetCurrentSalary", empNo, "NOW()");

                UpdateEmployeeDetail(connection, empNo,
                    otherFixedExtras, salaryAdjustmentExtraFixed,
                    totalFixedGross, newBasicSalary,
                    fixGrossSalary, currentSalary, totalExtraAmount);
            }

            connection.Close();
            lblMessage.Text = "Values calculated successfully.";
            lblMessage.ForeColor = System.Drawing.Color.Green;
            btncalculate.Enabled = false;
        }
    }

    private object GetFunctionValue(MySqlConnection connection, string functionName, string empNo, string extraParam = null)
    {
        string query = extraParam == null
            ? $"SELECT {functionName}('{empNo}')"
            : $"SELECT {functionName}('{empNo}', {extraParam})";
        try
        {
            using (MySqlCommand command = new MySqlCommand(query, connection))
            {
                return command.ExecuteScalar();
            }
        }
        catch (MySqlException ex)
        {
            var message = ex.Message;
            return null;
        }
    }

    /// <summary>
    /// Executes a COALESCE SQL query to fetch total extra amount.
    /// </summary>
    private object GetTotalExtraAmount(MySqlConnection connection, string empNo)
    {
        string query = @"
        SELECT 
            COALESCE(
                (SELECT SUM(a.Amount) 
                 FROM hr_employee_extras_fixed a 
                 WHERE a.Emp_no = @EmpNo 
                 AND a.Extra_TypeID = 33 
                 AND a.ToDate IS NULL
                ), 0
            ) AS TotalAmount";

        using (MySqlCommand command = new MySqlCommand(query, connection))
        {

            try
            {
                command.Parameters.AddWithValue("@EmpNo", empNo);
                return command.ExecuteScalar();
            }
            catch (MySqlException ex)
            {
                var message = ex.Message;
                return null;
            }
            catch (Exception ex)
            {
                var Message = ex.Message;
                return null;
            }
        }
    }

    /// <summary>
    /// Updates the hr_employeepersonaldetail table with the calculated values.
    /// </summary>
    private void UpdateEmployeeDetail(MySqlConnection connection, string empNo, object otherFixedExtras, object salaryAdjustmentExtraFixed,
                                      object totalFixedGross, object newBasicSalary, object fixGrossSalary, object currentSalary, object totalExtraAmount)
    {
        string updateQuery = @"
        UPDATE hr_employeepersonaldetail
        SET 
            OtherExtraFixed = @OtherFixedExtras,
            SalaryAdjustmentExtraFixed = @SalaryAdjustmentExtraFixed,
            TotalFixedGross = @TotalFixedGross,
            NewBasicSalary = @NewBasicSalary,
            FixGrossSalary = @FixGrossSalary,
            BasicSalary = @CurrentSalary
        WHERE Emp_No = @EmpNo";
        try
        {
            using (MySqlCommand command = new MySqlCommand(updateQuery, connection))
            {
                command.Parameters.AddWithValue("@OtherFixedExtras", otherFixedExtras ?? DBNull.Value);
                command.Parameters.AddWithValue("@SalaryAdjustmentExtraFixed", salaryAdjustmentExtraFixed ?? DBNull.Value);
                command.Parameters.AddWithValue("@TotalFixedGross", totalFixedGross ?? DBNull.Value);
                command.Parameters.AddWithValue("@NewBasicSalary", newBasicSalary ?? DBNull.Value);
                command.Parameters.AddWithValue("@FixGrossSalary", fixGrossSalary ?? DBNull.Value);
                command.Parameters.AddWithValue("@CurrentSalary", currentSalary ?? DBNull.Value);
                //command.Parameters.AddWithValue("@TotalExtraAmount", totalExtraAmount ?? DBNull.Value);
                command.Parameters.AddWithValue("@EmpNo", empNo);

                command.ExecuteNonQuery();
            }
        }
        catch (MySqlException ex)
        {
            var Message = ex.Message;

        }

    }

    protected void btnUpload_Click(object sender, EventArgs e)
    {
        if (FileUpload1.HasFile)
        {
            if (Path.GetExtension(FileUpload1.FileName).ToLower() != ".xlsx")
            {
                lblMessage.Text = "Only .xlsx Excel files are allowed.";
                lblMessage.ForeColor = System.Drawing.Color.Red;
                return;
            }

            try
            {
                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
                List<string> empNos = new List<string>();

                using (var package = new ExcelPackage(FileUpload1.PostedFile.InputStream))
                {
                    if (package.Workbook.Worksheets.Count == 0)
                    {
                        lblMessage.Text = "The Excel file does not contain any worksheets.";
                        return;
                    }

                    var worksheet = package.Workbook.Worksheets[0];
                    int rowCount = worksheet.Dimension.Rows;

                    for (int row = 2; row <= rowCount; row++)
                    {
                        var empNo = worksheet.Cells[row, 1].Text.Trim();
                        if (!string.IsNullOrEmpty(empNo))
                            empNos.Add(empNo);
                    }
                }

                if (empNos.Any())
                {
                    Session["UploadedEmpNos"] = empNos;
                    lblMessage.Text = "File uploaded and employee numbers extracted please CLick On Calculate Button ";
                    lblMessage.ForeColor = System.Drawing.Color.Green;
                    btncalculate.Enabled = true;
                }
                else
                {
                    lblMessage.Text = "No employee numbers found.";
                    lblMessage.ForeColor = System.Drawing.Color.Red;
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "File processing error: " + ex.Message;
                lblMessage.ForeColor = System.Drawing.Color.Red;
            }
        }
        else
        {
            lblMessage.Text = "Please select a file.";
            lblMessage.ForeColor = System.Drawing.Color.Red;
        }
    }





    protected void btnupdatesalarybreakups_Click(object sender, EventArgs e)
    {
        MySqlTransaction _transaction = null;

        if (SalaryBreakups.HasFile)
        {
            if (Path.GetExtension(SalaryBreakups.FileName).ToLower() != ".xlsx")
            {
                lblMessage.Text = "Only .xlsx Excel files are allowed.";
                lblMessage.ForeColor = System.Drawing.Color.Red;
                return;
            }

            try
            {
                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
                List<string> empNos = new List<string>();
                int processedCount = 0;
                int totalEmployees = 0;

                using (var package = new ExcelPackage(SalaryBreakups.PostedFile.InputStream))
                {
                    if (package.Workbook.Worksheets.Count == 0)
                    {
                        lblMessage.Text = "The Excel file does not contain any worksheets.";
                        return;
                    }

                    var worksheet = package.Workbook.Worksheets[0];
                    int rowCount = worksheet.Dimension.Rows;
                    totalEmployees = rowCount - 1;


                    for (int row = 2; row <= rowCount; row++)
                    {
                        var empNo = worksheet.Cells[row, 1].Text.Trim();

                        if (!string.IsNullOrEmpty(empNo))
                        {
                            if (empNo.Length <= 5)
                            {
                                empNo = empNo.PadLeft(14, '0');
                            }
                            string __trainingCode = "";
                            DataTable dt = GetEmployeeCode(DAL.GetConnection(), empNo);
                            if (dt.Rows.Count > 0)
                            {
                                __trainingCode = (dt.Rows[0]["Code"].ToString());
                            }

                            using (var _connection = DAL.GetConnection())
                            {
                                string sqlQuery = @"SELECT 
                                        hr.`Code`,
                                        hr.`Emp_No`,
                                        empdet.`NAME`,
                                        (SELECT COALESCE(SUM(a.Amount), 0) 
                                        FROM hr_employee_extras_fixed a
                                        WHERE a.Emp_no = hr.`Emp_No` AND a.Extra_TypeID != 33 AND a.ToDate IS NULL) AS Other_Fixed_Extras,
                                        (SELECT COALESCE(SUM(a.Amount), 0) 
                                        FROM hr_employee_extras_fixed a
                                        WHERE a.Emp_no = hr.`Emp_No` AND a.Extra_TypeID = 33 AND a.ToDate IS NULL) AS Salary_Adjustment,
                                        (SELECT NewBasicSalary(empDet.`Emp_No`,NOW())) as NewBasicSalary,
                                        (SELECT COALESCE(SUM(a.Fix_Amount), 0) FROM hr_allow_ded_details a INNER JOIN hr_employeead_details b ON b.AD_Code = a.Code  
                                        WHERE b.Emp_No = hr.Emp_No AND b.IsFixedAllownce = b'0' AND b.EffectiveTo IS NULL AND b.AD_Code IN (009424, 009178, 009177, 007234, 009421, 013147, 013148, 013149, 013150, 013151)) AS Medical_Deduction,
                                        (SELECT COALESCE(SUM(a.Fix_Amount), 0) FROM hr_allow_ded_details a INNER JOIN hr_employeead_details b ON b.AD_Code = a.Code  
                                        WHERE b.Emp_No = hr.Emp_No AND b.IsFixedAllownce = b'0' AND b.EffectiveTo IS NULL AND b.AD_Code IN (000061)) AS EOBI_Deduction,
                                        (SELECT COALESCE(SUM(a.Fix_Amount), 0) FROM hr_allow_ded_details a INNER JOIN hr_employeead_details b ON b.AD_Code = a.Code  
                                        WHERE b.Emp_No = hr.Emp_No AND b.IsFixedAllownce = b'0' AND b.EffectiveTo IS NULL AND b.AD_Code IN (008083,008143)) AS Internet_Deduction,
                                        (SELECT COALESCE(SUM(a.Fix_Amount), 0) FROM hr_allow_ded_details a INNER JOIN hr_employeead_details b ON b.AD_Code = a.Code  
                                        WHERE b.Emp_No = hr.Emp_No AND b.IsFixedAllownce = b'0' AND b.EffectiveTo IS NULL AND b.AD_Code IN (011934)) AS SESSI_Deduction,
                                        (SELECT COALESCE(SUM(a.amount), 0) FROM hr_penalty_fine a 
                                        WHERE a.Code = hr.Emp_No AND a.FineDate >= CONCAT(DATE_FORMAT(DATE_SUB(IFNULL(empDet.LEFT_DATE, CURDATE()), INTERVAL 1 MONTH), '%Y-%m'), '-26')) AS Claim_Deduction,
                                        (SELECT `FixGrossSalary`(hr.`Emp_No`)) AS FixGrossSalary,
                                        (SELECT `GrossSalaryWithFixAllownce`(hr.`Emp_No`)) as GrossSalaryWithFixAllownce,
                                        (SELECT GetEmpFuel(hr.`Emp_No`)) AS EmpFuel,
                                        (SELECT
                                        ((IFNULL((SELECT Amount FROM hr_employee_parttime WHERE emp_no = hr.`Emp_No` AND
                                        NOW() BETWEEN fromdate AND IFNULL(todate,'2099-08-28') ORDER BY CODE DESC LIMIT 1),0)+
                                        IFNULL((SELECT SUM(VALUE) amt 
                                        FROM hr_employeeextras WHERE emp_no=hr.`Emp_No` 
                                        AND YEAR=" + DateTime.Now.Year + " AND MONTH=" + DateTime.Now.Month + " AND `Extra_type`='A'),0)+ " +
                                                                          " (IFNULL((SELECT SUM(VALUE) amt FROM hr_employeeextras WHERE emp_no=hr.`Emp_No` AND YEAR=" + DateTime.Now.Year + " AND MONTH=" + DateTime.Now.Month + " AND `Extra_type`='D'),0) * ((SELECT `GetCurrentSalary`(hr.`Emp_No`,NOW()))/30))+ " +
                                                                          " (IFNULL((SELECT SUM(VALUE) amt FROM hr_employeeextras WHERE emp_no=hr.`Emp_No` AND YEAR=" + DateTime.Now.Year + " AND MONTH=" + DateTime.Now.Month + " AND `Extra_type`='H'),0) * ((((SELECT `GetCurrentSalary`(hr.`Emp_No`,NOW()))/30))/8)) + IFNULL((SELECT SUM(Amount) Amount FROM hr_employeecommissiondetails WHERE " +
                                                                          " Emp_No = hr.`Emp_No` AND YEAR = YEAR(CURRENT_DATE()) AND MONTH = MONTH(CURRENT_DATE()) GROUP BY CommType),0.00) ) " +
                                                                          " +(IFNULL(( SELECT SUM(`Fix_Amount`) FROM `hr_allow_ded_details` al " +
                                                                          " INNER JOIN `hr_employeead_details` ad ON ad.`AD_Code` = al.`Code` " +
                                                                          " WHERE ad.`Emp_No` = hr.`Emp_No` AND ad.IsFixedAllownce = b'0' AND al.Type='A' AND ad.AD_Code not IN ('009424', '009178', '009177', '007234', '000061','011934','008083','008143') AND ad.`EffectiveTo` IS NULL),0)) " +
                                                                          " ) ) AS OtherAllownces, hr.`EffectiveFrom`,hr.`EffectiveTo`, hr.`amtCash`,hr.`current_flag`,hr.comments " +
                                                                          " FROM `hr_employeesalarydetails` hr INNER JOIN `hr_employeepersonaldetail` empDet ON hr.`Emp_No`=empDet.`EMP_NO` " +
                                                                          " WHERE hr.`Code`=@Code order by hr.`Code` asc";

                                var _salaryDetailList = DAL.ExecuteDataTable(_connection, CommandType.Text, sqlQuery, new MySqlParameter("@Code", __trainingCode));

                                if (_salaryDetailList != null && _salaryDetailList.Rows.Count > 0)
                                {

                                    txtSalaryDetailCode.Text = _salaryDetailList.Rows[0]["Code"].ToString();
                                    txtEmployeeCode.Text = _salaryDetailList.Rows[0]["Emp_No"].ToString();
                                    txtEmployeeDescription.Text = _salaryDetailList.Rows[0]["NAME"].ToString();
                                    txtSalaryAmount.Text = _salaryDetailList.Rows[0]["FixGrossSalary"].ToString();
                                    txtIncrementAmount.Text = _salaryDetailList.Rows[0]["FixGrossSalary"].ToString();
                                    txtAmountCash.Text = _salaryDetailList.Rows[0]["amtCash"].ToString();

                                    txtsalaryadj.Text = Math.Round(Convert.ToDecimal(_salaryDetailList.Rows[0]["Salary_Adjustment"]), 2).ToString();
                                    txtnewbasicsalary.Text = Math.Round(Convert.ToDecimal(_salaryDetailList.Rows[0]["NewBasicSalary"]), 2).ToString();
                                    txtinternet.Text = Math.Round(Convert.ToDecimal(_salaryDetailList.Rows[0]["Internet_Deduction"]), 2).ToString();
                                    txtotherfixed.Text = Math.Round(Convert.ToDecimal(_salaryDetailList.Rows[0]["Other_Fixed_Extras"]), 2).ToString();
                                    txtmedicalded.Text = Math.Round(Convert.ToDecimal(_salaryDetailList.Rows[0]["Medical_Deduction"]), 2).ToString();
                                    txtclaimded.Text = Math.Round(Convert.ToDecimal(_salaryDetailList.Rows[0]["Claim_Deduction"]), 2).ToString();
                                    txteobided.Text = Math.Round(Convert.ToDecimal(_salaryDetailList.Rows[0]["EOBI_Deduction"]), 2).ToString();
                                    txtsessided.Text = Math.Round(Convert.ToDecimal(_salaryDetailList.Rows[0]["SESSI_Deduction"]), 2).ToString();

                                    _effectiveFrom.SelectedDate = Convert.ToDateTime(_salaryDetailList.Rows[0]["EffectiveFrom"]);


                                    if (_salaryDetailList.Rows[0]["current_flag"].ToString() == "C")
                                    {
                                        rdbCash.Checked = true;
                                        rdbBank.Checked = false;
                                        rdbchk.Checked = false;
                                        txtAmountCash.Enabled = false;
                                        banktax.Visible = false;
                                    }
                                    else
                                    {
                                        if (_salaryDetailList.Rows[0]["current_flag"].ToString() == "B")
                                        {
                                            rdbBank.Checked = true;
                                            rdbchk.Checked = false;
                                        }
                                        else
                                        {
                                            rdbBank.Checked = false;
                                            rdbchk.Checked = true;
                                        }
                                        rdbCash.Checked = false;
                                        txtAmountCash.Enabled = true;
                                        banktax.Visible = true;
                                    }

                                    txtComments.Text = _salaryDetailList.Rows[0]["Comments"].ToString();
                                    txtEmployeeCode.Enabled = false;
                                    txtEmployeeDescription.Enabled = false;


                                    int curyear = DateTime.Now.Year;
                                    int curmonth = DateTime.Now.Month - 1;

                                    var result = DAL.ExecuteScalar(_connection, CommandType.Text,
                                        "SELECT 1 FROM hr_salaryprocessed_hdr hsh WHERE hsh.SalaryYear='" + curyear +
                                        "' AND hsh.SalaryMonth='" + curmonth + "' AND hsh.Emp_No='" + txtEmployeeCode.Text.Trim() + "'");

                                    if (result != null && result != DBNull.Value)
                                    {
                                        txtSalaryAmount.Enabled = false;
                                        txtIncrementAmount.Enabled = false;
                                        txtEffectiveFrom.Enabled = false;
                                    }
                                    else
                                    {
                                        txtSalaryAmount.Enabled = true;
                                        txtIncrementAmount.Enabled = true;
                                        txtEffectiveFrom.Enabled = true;
                                    }


                                    GLService service = new GLService();
                                    var serviceResult = service.EmployeeBasicAndNetSalary(txtEmployeeCode.Text.Trim(),
                                        txtEmployeeCode.Text.Trim(), DateTime.Now.ToString());

                                    if (serviceResult != "0")
                                    {
                                        var splitedValue = serviceResult.Split('~');
                                        if (splitedValue.Length == 2)
                                        {
                                            decimal bSal = Convert.ToDecimal(splitedValue[0]);
                                            if (Convert.ToDecimal(txtSalaryAmount.Text) >= 40000)
                                            {
                                                txtFixBasicSalary.Text = string.Empty;
                                                txtbasicsalary.Text = bSal.ToString();
                                            }
                                            else
                                            {
                                                txtFixBasicSalary.Text = string.Empty;
                                                txtbasicsalary.Text = bSal.ToString();
                                            }

                                            txtGrossSalary.Text = splitedValue[1];
                                            if (Convert.ToDecimal(txtGrossSalary.Text) >= 40000 && string.IsNullOrEmpty(txtFixBasicSalary.Text))
                                            {

                                                txtbasicsalary.Text = Math.Round((Convert.ToDecimal(_salaryDetailList.Rows[0]["FixGrossSalary"]) * 65) / 100, 2).ToString();

                                                decimal basic = Convert.ToDecimal(txtbasicsalary.Text);
                                                decimal allAmt = Convert.ToDecimal(_salaryDetailList.Rows[0]["FixGrossSalary"]) - Convert.ToDecimal(txtbasicsalary.Text);

                                                txtHouseRent.Text = Math.Round((basic * 30 / 100), 0).ToString("F0");
                                                txtMedical.Text = Math.Round((basic * 10 / 100), 0).ToString("F0");
                                                txtUtility.Text = Math.Round((allAmt - (Convert.ToDecimal(txtHouseRent.Text) + Convert.ToDecimal(txtMedical.Text))), 0).ToString("F0");

                                                txtFuel.Text = _salaryDetailList.Rows[0]["EmpFuel"].ToString();
                                                txtOtherAllownces.Text = Math.Round(Convert.ToDecimal(_salaryDetailList.Rows[0]["OtherAllownces"]), 2).ToString();

                                                decimal grossSal = basic + allAmt + Convert.ToDecimal(txtOtherAllownces.Text) + Convert.ToDecimal(txtFuel.Text);
                                                txtGrossSalary.Text = Math.Round(grossSal, 2).ToString();

                                                decimal salaryAdj = Convert.ToDecimal(txtsalaryadj.Text);
                                                decimal otherFixed = Convert.ToDecimal(txtotherfixed.Text);
                                                decimal fuelData = Convert.ToDecimal(txtFuel.Text);
                                                decimal fixgross = Convert.ToDecimal(txtSalaryAmount.Text);

                                                decimal totalGross = Math.Round(salaryAdj + fixgross, 2);
                                                decimal totalgrossfixed = Math.Round(otherFixed + fuelData + totalGross, 2);
                                                txtGrossSalary.Text = totalgrossfixed.ToString("F2");
                                                txttotalgross.Text = totalGross.ToString("F2");
                                                txttotalfixedallownce.Text = Math.Round(Convert.ToDecimal(txtHouseRent.Text) + Convert.ToDecimal(txtMedical.Text) + Convert.ToDecimal(txtUtility.Text), 2).ToString();
                                            }
                                            else if (Convert.ToDecimal(txtGrossSalary.Text) < 40000 && string.IsNullOrEmpty(txtFixBasicSalary.Text))
                                            {

                                                txtbasicsalary.Text = Math.Round((Convert.ToDecimal(_salaryDetailList.Rows[0]["FixGrossSalary"]) * 80) / 100, 0).ToString();

                                                decimal basic = Convert.ToDecimal(txtbasicsalary.Text);
                                                decimal allAmt = Convert.ToDecimal(_salaryDetailList.Rows[0]["FixGrossSalary"]) - Convert.ToDecimal(txtbasicsalary.Text);

                                                txtHouseRent.Text = Math.Round((basic * 13.93m / 100), 0).ToString("F0");
                                                txtMedical.Text = Math.Round((basic * 2.59m / 100), 0).ToString("F0");
                                                txtUtility.Text = Math.Round((allAmt - (Convert.ToDecimal(txtHouseRent.Text) + Convert.ToDecimal(txtMedical.Text))), 0).ToString("F0");

                                                txtFuel.Text = _salaryDetailList.Rows[0]["EmpFuel"].ToString();
                                                txtOtherAllownces.Text = Math.Round(Convert.ToDecimal(_salaryDetailList.Rows[0]["OtherAllownces"]), 2).ToString();

                                                // decimal grossSal = basic + allAmt + Convert.ToDecimal(txtOtherAllownces.Text) + Convert.ToDecimal(txtFuel.Text);
                                                decimal grossSal = Convert.ToDecimal(txtGrossSalary.Text);
                                                txtGrossSalary.Text = Math.Round(grossSal, 2).ToString();

                                                decimal salaryAdj = Convert.ToDecimal(txtsalaryadj.Text);
                                                decimal otherFixed = Convert.ToDecimal(txtotherfixed.Text);
                                                decimal fuelData = Convert.ToDecimal(txtFuel.Text);
                                                decimal fixgross = Convert.ToDecimal(txtSalaryAmount.Text);

                                                decimal totalGross = Math.Round(salaryAdj + fixgross, 2);
                                                //decimal totalgrossfixed = Math.Round(otherFixed + fuelData + totalGross, 2);
                                                decimal totalgrossfixed = Math.Round(totalGross, 2);
                                                txtGrossSalary.Text = totalgrossfixed.ToString("F2");
                                                txttotalgross.Text = totalGross.ToString("F2");
                                                txttotalfixedallownce.Text = Math.Round(Convert.ToDecimal(txtHouseRent.Text) + Convert.ToDecimal(txtMedical.Text) + Convert.ToDecimal(txtUtility.Text), 2).ToString();
                                            }
                                            else
                                            {
                                                txtHouseRent.Text = string.Empty;
                                                txtMedical.Text = string.Empty;
                                                txtUtility.Text = string.Empty;
                                                txtFuel.Text = _salaryDetailList.Rows[0]["EmpFuel"].ToString();
                                                txtOtherAllownces.Text = _salaryDetailList.Rows[0]["OtherAllownces"].ToString();

                                                decimal salaryAdj = Convert.ToDecimal(txtsalaryadj.Text);
                                                decimal otherFixed = Convert.ToDecimal(txtotherfixed.Text);
                                                decimal fuelData = Convert.ToDecimal(txtFuel.Text);
                                                decimal fixgross = Convert.ToDecimal(txtSalaryAmount.Text);

                                                decimal totalGross = Math.Round(salaryAdj + fixgross, 2);
                                                decimal totalgrossfixed = Math.Round(otherFixed + fuelData + totalGross, 2);
                                                txtGrossSalary.Text = totalGross.ToString("F2");
                                            }
                                        }
                                        else
                                        {
                                            txtbasicsalary.Text = "0";
                                            txtGrossSalary.Text = "0";
                                        }




                                        if (new List<string> { "135", "125", "163" }.Contains(StateHelper.userid))
                                        {
                                            //MySqlTransaction _transaction = null;
                                            try
                                            {
                                                var currentflag = "";
                                                if (rdbCash.Checked)
                                                {
                                                    currentflag = "C";
                                                }
                                                else if (rdbchk.Checked)
                                                {
                                                    currentflag = "Q";
                                                }
                                                else
                                                {
                                                    currentflag = "B";
                                                }
                                                chkPaymentMode.Checked = false;
                                                if (chkPaymentMode.Checked)
                                                {
                                                    List<MySqlParameter> paramaters = new List<MySqlParameter>
                                                                      {
                                                                          new MySqlParameter("@Code",txtSalaryDetailCode.Text.Trim()),
                                                                          new MySqlParameter("@Emp_No",txtEmployeeCode.Text.Trim()),
                                                                          new MySqlParameter("@Current_Flag",currentflag),
                                                                          new MySqlParameter("@UpdatedBy",StateHelper.userid),
                                                                          new MySqlParameter("@Updated_Date",DateTime.Now)
                                                                      };

                                                    int noOfRowsUpdated = DAL.ExecuteNonQuery(_connection, CommandType.Text,
                                                        "UPDATE hr_employeesalarydetails SET Current_Flag = @Current_Flag, UpdatedBy = @UpdatedBy, Updated_Date = @Updated_Date WHERE Code = @Code ; ",
                                                        paramaters.ToArray());

                                                    if (noOfRowsUpdated == -1)
                                                    {
                                                        throw new ArgumentException("Error while updating data in the database");
                                                    }

                                                    getdata();
                                                    buttonscheck();
                                                    message("Record updated Successfully", false);
                                                }
                                                else
                                                {
                                                    string _sqlQuery = @"  
                                                                          SET @salAmt = " + Convert.ToDecimal(string.IsNullOrEmpty(txtbasicsalary.Text) ? txtFixBasicSalary.Text : txtbasicsalary.Text) +
                                                        " - ((SELECT IFNULL(SUM(IFNULL(inc.Amount,0)),0) FROM hr_increment inc " +
                                                        " WHERE TRIM(inc.ID)='" + txtEmployeeCode.Text + "' AND fromDate<=NOW() AND inc.Type='I')- " +
                                                        " (SELECT IFNULL(SUM(IFNULL(inc.Amount,0)),0) FROM hr_increment inc " +
                                                        " WHERE TRIM(inc.ID)= '" + txtEmployeeCode.Text + "' AND fromDate<=NOW() AND inc.Type='D')); " +
                                                        "UPDATE hr_employeesalarydetails SET SalaryAmount=@salAmt, EffectiveFrom=@EffectiveFrom, " +
                                                        " IncrementAmount= @salAmt, Current_Flag = @Current_Flag,AmtCash = @AmtCash,Comments = @Comments, " +
                                                        " UpdatedBy = @UpdatedBy,Updated_Date = @Updated_Date WHERE Code = @Code ;";

                                                    if (string.IsNullOrEmpty(txtFixBasicSalary.Text) && Convert.ToDecimal(txtSalaryAmount.Text) >= 40000)
                                                    {

                                                        decimal hR = !string.IsNullOrEmpty(txtHouseRent.Text) ? Math.Round(Convert.ToDecimal(txtHouseRent.Text)) : 0;
                                                        decimal med = !string.IsNullOrEmpty(txtMedical.Text) ? Math.Round(Convert.ToDecimal(txtMedical.Text)) : 0;
                                                        decimal utility = !string.IsNullOrEmpty(txtUtility.Text) ? Math.Round(Convert.ToDecimal(txtUtility.Text)) : 0;

                                                        var allowncesCodes = _connection.QueryAsync<EmpAllowncesDetail>(
                                                            @"SELECT * FROM (
                                                                                  SELECT 1 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` 
                                                                                  WHERE `TYPE` = 'A' AND (FUllName LIKE '%HOUSE%' OR SHortName = 'HR') AND `Fix_Amount` = @hRent 
                                                                                  UNION
                                                                                  SELECT 2 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` 
                                                                                  WHERE `TYPE` = 'A' AND (FUllName LIKE '%MEDICAL%' OR SHortName = 'MD') AND `Fix_Amount` = @medical 
                                                                                  UNION
                                                                                  SELECT 3 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` 
                                                                                  WHERE `TYPE` = 'A' AND (FUllName LIKE '%UTILITY%' OR SHortName = 'UT') AND `Fix_Amount` = @utility
                                                                              ) AS xb GROUP BY xb.Id",
                                                            new { @hRent = hR, @medical = med, @utility = utility },
                                                            commandTimeout: int.MaxValue).Result;

                                                        var dictionary = new Dictionary<int, string> {
                                                                              { 1, "House Rent " + hR },
                                                                              { 2, "Medical " + med },
                                                                              { 3, "Utility " + utility }
                                                                          };

                                                        var ShortName = new Dictionary<int, string> {
                                                                              { 1, "HR" },
                                                                              { 2, "MD" },
                                                                              { 3, "UT" }
                                                                          };

                                                        var glCodes = new Dictionary<int, int> {
                                                                              { 1, 164 },
                                                                              { 2, 167 },
                                                                              { 3, 164 }
                                                                          };

                                                        if (allowncesCodes.ToList().Count == 0)
                                                        {
                                                            string QueryinsertAllownces = string.Empty;
                                                            for (int i = 1; i <= 3; i++)
                                                            {
                                                                string val = dictionary.Single(x => x.Key == i).Value;
                                                                string shtName = ShortName.Single(x => x.Key == i).Value;
                                                                int glCodeID = glCodes.Single(x => x.Key == i).Value;

                                                                QueryinsertAllownces += @"SET @CID = (SELECT RIGHT(CONCAT('000000',MAX(Code)+1),6) AS Code FROM `hr_allow_ded_details`);
                                                                                      Insert into hr_allow_ded_details Values(@CID,'" + val + "','" + shtName + "','A',0," +
                                                                    Regex.Match(val, @"\d+").Value + ",'M','NIL','Fix Allownced','" + StateHelper.userid + "','" +
                                                                    DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "','" + StateHelper.userid + "','" +
                                                                    DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "'," + glCodeID + ");";
                                                            }

                                                            DAL.ExecuteNonQuery(_connection, CommandType.Text, QueryinsertAllownces);
                                                            allowncesCodes = _connection.QueryAsync<EmpAllowncesDetail>(@"SELECT * FROM (SELECT 1 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%HOUSE%' OR SHortName = 'HR') AND `Fix_Amount` = @hRent 
                                  UNION
                                  SELECT 2 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%MEDICAL%' OR SHortName = 'MD') AND `Fix_Amount` = @medical 
                                  UNION
                                  SELECT 3 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%UTILITY%' OR SHortName = 'UT') AND `Fix_Amount` = @utility  
                                  UNION
                                  SELECT 4 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%Entertainment%' OR SHortName = 'ENT') AND `Fix_Amount` =  @entr 
                                  UNION
                                  SELECT 5 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%CONVEYANCE%' OR SHortName = 'CA') AND `Fix_Amount` = @conv 
                                  UNION
                                  SELECT 6 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%COLA%') AND `Fix_Amount` = @cola ) AS xb GROUP BY xb.Id", new { @hRent = txtHouseRent.Text, @medical = txtMedical.Text, @utility = txtUtility.Text }, commandTimeout: int.MaxValue).Result;


                                                        }

                                                        DateTime now = DateTime.Now;
                                                        int effectiveToMonth = now.Month == 1 ? 12 : now.Month - 1;
                                                        int effectiveToYear = now.Month == 1 ? now.Year - 1 : now.Year;
                                                        DateTime allowanceFromToDate = new DateTime(effectiveToYear, effectiveToMonth, 26);
                                                        DateTime allowanceEffetiveDate = new DateTime(effectiveToYear, effectiveToMonth, 25);
                                                        string allowanceFromToStr = allowanceEffetiveDate.ToString("yyyy-MM-dd");
                                                        string allowanceEffectiveToStr = allowanceFromToDate.ToString("yyyy-MM-dd");

                                                        if (allowncesCodes.ToList().Count > 0)
                                                        {
                                                            string _insertQuery = @"UPDATE hr_employeead_details SET `EffectiveTo` = '" + allowanceFromToStr +
                                                                "' WHERE Emp_no = '" + txtEmployeeCode.Text.ToString() +
                                                                "' AND `EffectiveTo` IS NULL and AD_CODE NOT IN (000061, 011934, 008083, 008143, 007234, 009177, 009178, 009421, 013147, 013148, 013149, 013150, 013151);";

                                                            for (int i = 1; i <= 3; i++)
                                                            {
                                                                var allownceObj = allowncesCodes.FirstOrDefault(x => x.ID == i);
                                                                if (allownceObj == null)
                                                                {
                                                                    string val = dictionary.Single(x => x.Key == i).Value;
                                                                    string shtName = ShortName.Single(x => x.Key == i).Value;
                                                                    int glCodeID = glCodes.Single(x => x.Key == i).Value;

                                                                    string QueryinsertAllowncesSingle = @"SET @CID = (SELECT RIGHT(CONCAT('000000',MAX(Code)+1),6) AS Code FROM `hr_allow_ded_details`);
                                                                                          Insert into hr_allow_ded_details Values(@CID,'" + val + "','" + shtName + "','A',0," +
                                                                        Regex.Match(val, @"\d+").Value + ",'M','NIL','Fixed Allownce','" + StateHelper.userid + "','" +
                                                                        DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "','" + StateHelper.userid + "','" +
                                                                        DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "'," + glCodeID + ");";

                                                                    DAL.ExecuteNonQuery(_connection, CommandType.Text, QueryinsertAllowncesSingle);
                                                                }

                                                                _insertQuery += @"
                                                                                      SET @CID = (SELECT RIGHT(CONCAT('000000',MAX(Code)+1),6) AS Code FROM `hr_employeead_details`);
                                                                                      INSERT INTO hr_employeead_details 
                                                                                      VALUES(@CID, '" + txtEmployeeCode.Text + @"', '" + allownceObj.Code + @"', 
                                                                                      '" + allowanceEffectiveToStr + @"', NULL, " + _effectiveFrom.SelectedDate.Value.Year + @", NULL, 
                                                                                      'Salary Breakup', b'1', '" + StateHelper.userid + @"', NOW(), '" + StateHelper.userid + @"', NOW());";
                                                            }

                                                            DAL.ExecuteNonQuery(_connection, CommandType.Text, _insertQuery);
                                                        }
                                                    }
                                                    else if (string.IsNullOrEmpty(txtFixBasicSalary.Text) && Convert.ToDecimal(txtSalaryAmount.Text) < 40000)
                                                    {
                                                        decimal hR = !string.IsNullOrEmpty(txtHouseRent.Text) ? Math.Round(Convert.ToDecimal(txtHouseRent.Text)) : Convert.ToDecimal(txtHouseRent.Text);
                                                        decimal med = !string.IsNullOrEmpty(txtMedical.Text) ? Math.Round(Convert.ToDecimal(txtMedical.Text)) : Convert.ToDecimal(txtMedical.Text);
                                                        decimal utility = !string.IsNullOrEmpty(txtUtility.Text) ? Math.Round(Convert.ToDecimal(txtUtility.Text)) : Convert.ToDecimal(txtUtility.Text);
                                                        //decimal ent = !string.IsNullOrEmpty(txtEntertainment.Text) ? Math.Round(Convert.ToDecimal(txtEntertainment.Text)) : Convert.ToDecimal(txtEntertainment.Text);
                                                        //decimal conv = !string.IsNullOrEmpty(txtConveyance.Text) ? Math.Round(Convert.ToDecimal(txtConveyance.Text)) : Convert.ToDecimal(txtConveyance.Text);
                                                        //decimal cola = !string.IsNullOrEmpty(txtCOLA.Text) ? Math.Round(Convert.ToDecimal(txtCOLA.Text)) : Convert.ToDecimal(txtCOLA.Text);

                                                        var allowncesCodes = _connection.QueryAsync<EmpAllowncesDetail>(@"SELECT * FROM (SELECT 1 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%HOUSE%' OR SHortName = 'HR') AND `Fix_Amount` = @hRent 
                                  UNION
                                  SELECT 2 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%MEDICAL%' OR SHortName = 'MD') AND `Fix_Amount` = @medical 
                                  UNION
                                  SELECT 3 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%UTILITY%' OR SHortName = 'UT') AND `Fix_Amount` = @utility  
                                  UNION
                                  SELECT 4 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%Entertainment%' OR SHortName = 'ENT') AND `Fix_Amount` =  @entr 
                                  UNION
                                  SELECT 5 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%CONVEYANCE%' OR SHortName = 'CA') AND `Fix_Amount` = @conv 
                                  UNION
                                  SELECT 6 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%COLA%') AND `Fix_Amount` = @cola ) AS xb GROUP BY xb.Id", new { @hRent = hR, @medical = med, @utility = utility }, commandTimeout: int.MaxValue).Result;


                                                        var dictionary = new Dictionary<int, string> { { 1, "House Rent " + hR }, { 2, "Medical " + med }, { 3, "Utility " + utility } };
                                                        var ShortName = new Dictionary<int, string> { { 1, "HR" }, { 2, "MD" }, { 3, "UT" } /*, { 4, "ENT" }, { 5, "CN" }, { 6, "COLA" } */ };
                                                        var glCodes = new Dictionary<int, int> { { 1, 164 }, { 2, 167 }, { 3, 164 } /* , { 4, 263 }, { 5, 306 }, { 6, 164 } */ };

                                                        if (allowncesCodes.ToList().Count == 0)
                                                        {
                                                            string QueryinsertAllownces = string.Empty;
                                                            for (int i = 1; i <= 3; i++)
                                                            {
                                                                string val = dictionary.Single(x => x.Key == i).Value;
                                                                string shtName = ShortName.Single(x => x.Key == i).Value;
                                                                int glCodeID = glCodes.Single(x => x.Key == i).Value;

                                                                QueryinsertAllownces += @"SET @CID = (SELECT RIGHT(CONCAT('000000',MAX(Code)+ 1),6) AS Code FROM `hr_allow_ded_details`);
                                                            Insert into hr_allow_ded_details Values(@CID,'" + val + "','" + shtName + "','A',0," + Regex.Match(val, @"\d+").Value + ",'M','NIL','Fix Allownced','" + StateHelper.userid + "','" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "','" + StateHelper.userid + "','" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "'," + glCodeID + ");";
                                                            }

                                                            DAL.ExecuteNonQuery(_connection, CommandType.Text, QueryinsertAllownces);


                                                            var abc = _connection.QueryAsync<EmpAllowncesDetail>(@"SELECT * FROM (
                                  SELECT 1 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%HOUSE%' OR SHortName = 'HR') AND `Fix_Amount` = @hRent 
                                  UNION
                                  SELECT 2 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%MEDICAL%' OR SHortName = 'MD') AND `Fix_Amount` = @medical 
                                  UNION
                                  SELECT 3 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%UTILITY%' OR SHortName = 'UT') AND `Fix_Amount` = @utility  
                                  UNION
                                  SELECT 4 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%Entertainment%' OR SHortName = 'ENT') AND `Fix_Amount` =  @entr 
                                  UNION
                                  SELECT 5 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%CONVEYANCE%' OR SHortName = 'CA') AND `Fix_Amount` = @conv 
                                  UNION
                                  SELECT 6 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%COLA%') AND `Fix_Amount` = @cola ) AS xb GROUP BY xb.Id", new { @hRent = txtHouseRent.Text, @medical = txtMedical.Text, @utility = txtUtility.Text }, commandTimeout: int.MaxValue).Result;


                                                            allowncesCodes = abc;

                                                        }

                                                        DateTime now = DateTime.Now;
                                                        int effectiveToMonth = now.Month == 1 ? 12 : now.Month - 1;
                                                        int effectiveToYear = now.Month == 1 ? now.Year - 1 : now.Year;
                                                        DateTime allowanceFromToDate = new DateTime(effectiveToYear, effectiveToMonth, 26);
                                                        DateTime allowanceEffetiveDate = new DateTime(effectiveToYear, effectiveToMonth, 25);
                                                        string allowanceFromToStr = allowanceEffetiveDate.ToString("yyyy-MM-dd");
                                                        string allowanceEffectiveToStr = allowanceFromToDate.ToString("yyyy-MM-dd");
                                                        if (allowncesCodes.ToList().Count > 0)
                                                        {
                                                            // New Allowence list which is not closed 000061, 011934, 008083, 008143, 007234, 009177, 009178, 009421, 013147, 013148, 013149, 013150, 013151
                                                            // and old Allowence which is implement before New Allowence list in the query 000061,007234,008083,008143,009177,009178,009421,011934
                                                            string _insertQuery = string.Empty;
                                                            _insertQuery = @"UPDATE hr_employeead_details SET `EffectiveTo` = '" + allowanceFromToStr + "'  WHERE Emp_no = '" + txtEmployeeCode.Text.ToString() + "' AND `EffectiveTo` IS NULL  and AD_CODE NOT IN (000061, 011934, 008083, 008143, 007234, 009177, 009178, 009421, 013147, 013148, 013149, 013150, 013151);";

                                                            for (int i = 1; i <= 3; i++)
                                                            {
                                                                var allownceObj = allowncesCodes.FirstOrDefault(x => x.ID == i);
                                                                if (allownceObj == null)
                                                                {
                                                                    string val = dictionary.Single(x => x.Key == i).Value;
                                                                    string shtName = ShortName.Single(x => x.Key == i).Value;
                                                                    int glCodeID = glCodes.Single(x => x.Key == i).Value;

                                                                    string QueryinsertAllowncesSingle = @"SET @CID = (SELECT RIGHT(CONCAT('000000',MAX(Code)+ 1),6) AS Code FROM `hr_allow_ded_details`);
                                                                Insert into hr_allow_ded_details Values(@CID,'" + val + "','" + shtName + "','A',0," + Regex.Match(val, @"\d+").Value + ",'M','NIL','Fixed Allownce','" + StateHelper.userid + "','" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "','" + StateHelper.userid + "','" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "'," + glCodeID + ");";


                                                                    DAL.ExecuteNonQuery(_connection, CommandType.Text, QueryinsertAllowncesSingle);
                                                                    // throw new ArgumentException(val+" Allownce not Found.Firstly Open Allownce!");
                                                                }
                                                                //            _insertQuery += @"
                                                                //SET @CID = (SELECT RIGHT(CONCAT('000000',MAX(Code)+ 1),6) AS Code FROM `hr_employeead_details`);
                                                                //INSERT INTO hr_employeead_details VALUES (@CID,'" + txtEmployeeCode.Text + "','" + allownceObj.Code + "',Now(),NULL," + _effectiveFrom.SelectedDate.Value.Year + ",NULL,'Salary Breakup',b'1','" + StateHelper.userid + "',Now(),'" + StateHelper.userid + "',Now());";

                                                                //        }

                                                                _insertQuery += @"
                                  SET @CID = (SELECT RIGHT(CONCAT('000000',MAX(Code)+ 1),6) AS Code FROM `hr_employeead_details`);
                                  INSERT INTO hr_employeead_details 
                                  VALUES(@CID, '" + txtEmployeeCode.Text + @"', '" + allownceObj.Code + @"', 
                                  '" + allowanceEffectiveToStr + @"', NULL, " + _effectiveFrom.SelectedDate.Value.Year + @", NULL, 
                                  'Salary Breakup', b'1', '" + StateHelper.userid + @"', NOW(), '" + StateHelper.userid + @"', NOW());";
                                                            }

                                                            DAL.ExecuteNonQuery(_connection, CommandType.Text, _insertQuery);

                                                        }

                                                    }

                                                    DataRow lastEffectiveFromDate = ValidatePageUpdate(_connection);

                                                    List<MySqlParameter> paramaters = new List<MySqlParameter>
                                                                      {
                                                                          new MySqlParameter("@Code",txtSalaryDetailCode.Text.Trim()),
                                                                          new MySqlParameter("@Emp_No",txtEmployeeCode.Text.Trim()),
                                                                          new MySqlParameter("@SalaryAmount",txtSalaryAmount.Text.Trim()),
                                                                          new MySqlParameter("@EffectiveFrom",_effectiveFrom.SelectedDate),
                                                                          new MySqlParameter("@IncrementAmount",string.IsNullOrEmpty(txtIncrementAmount.Text)?DBNull.Value:(object)txtIncrementAmount.Text.Trim()),
                                                                          new MySqlParameter("@Current_Flag",currentflag),
                                                                          new MySqlParameter("@AmtCash",string.IsNullOrEmpty(txtAmountCash.Text)?"0":(object)txtAmountCash.Text.Trim()),
                                                                          new MySqlParameter("@Comments",string.IsNullOrEmpty(txtComments.Text)?DBNull.Value:(object)txtComments.Text.Trim()),
                                                                          new MySqlParameter("@CreatedBy",StateHelper.userid),
                                                                          new MySqlParameter("@Created_Date",DateTime.Now),
                                                                          new MySqlParameter("@UpdatedBy",StateHelper.userid),
                                                                          new MySqlParameter("@Updated_Date",DateTime.Now)
                                                                      };
                                                    ModeUpdate.Value = "1";
                                                    if (lastEffectiveFromDate != null && ModeUpdate.Value == "0")
                                                    {
                                                        _sqlQuery += "Update hr_employeesalarydetails Set EffectiveTo=@EffectiveFromCurrent where Code=@lastestCode;";
                                                        paramaters.Add(new MySqlParameter("@lastestCode", lastEffectiveFromDate.Field<string>("Code")));
                                                        paramaters.Add(new MySqlParameter("@EffectiveFromCurrent", _effectiveFrom.SelectedDate.Value.AddDays(-1)));
                                                    }


                                                    _transaction = _connection.BeginTransaction();


                                                    var _params = new MySqlParameter[] {
                                                                          new MySqlParameter("@Code",txtSalaryDetailCode.Text.Trim()),
                                                                          new MySqlParameter("@Emp_No",txtEmployeeCode.Text.Trim())
                                                                      };

                                                    LCS.AuditChanges(_connection, "hr_employeesalarydetails", "U", _params);
                                                    int noOfRowsUpdated = DAL.ExecuteNonQuery(_connection, CommandType.Text, _sqlQuery, paramaters.ToArray());

                                                    if (noOfRowsUpdated == -1)
                                                    {
                                                        throw new ArgumentException("Error while updating data in the database");
                                                    }

                                                    _transaction.Commit();
                                                    //getdata();
                                                    //buttonscheck();
                                                    //message("Record updated Successfully", false);
                                                }
                                            }

                                            catch (ArgumentException ex)
                                            {
                                                try
                                                {
                                                    if (_transaction != null && _transaction.Connection != null && _transaction.Connection.State == ConnectionState.Open)
                                                        _transaction.Rollback();
                                                }
                                                catch (Exception exx)
                                                {
                                                    ErrorLogger.LogError(exx);
                                                }
                                                message(ex.Message, true);
                                            }
                                            catch (MySqlException ex)
                                            {
                                                try
                                                {
                                                    if (_transaction != null && _transaction.Connection != null && _transaction.Connection.State == ConnectionState.Open)
                                                        _transaction.Rollback();
                                                }
                                                catch (Exception exx)
                                                {
                                                    ErrorLogger.LogError(exx);
                                                }
                                                ErrorLogger.LogError(ex);
                                                message("Database Error", true);
                                            }
                                            catch (Exception ex)
                                            {
                                                try
                                                {
                                                    if (_transaction != null && _transaction.Connection != null && _transaction.Connection.State == ConnectionState.Open)
                                                        _transaction.Rollback();
                                                }
                                                catch (Exception exx)
                                                {
                                                    ErrorLogger.LogError(exx);
                                                }
                                                ErrorLogger.LogError(ex);
                                                message("Unknown Error", true);
                                            }
                                        }
                                        else
                                        {
                                            message("You are not a authorized person modify this record.", true);
                                        }
                                        processedCount++;
                                    }
                                }
                            }
                        }


                    }
                    if (processedCount > 0)
                    {


                        getdata();
                        buttonscheck();
                        message($"Record updated Successfully", false);
                    }
                    else
                    {
                        lblMessage.Text = "No valid employee records found in the file.";
                        lblMessage.ForeColor = System.Drawing.Color.Red;
                    }

                }
            }
            catch (Exception ex)
            {
                ErrorLogger.LogError(ex);
                lblMessage.Text = "Error processing file: " + ex.Message;
                lblMessage.ForeColor = System.Drawing.Color.Red;
            }
        }
        else
        {
            lblMessage.Text = "Please select a file to upload.";
            lblMessage.ForeColor = System.Drawing.Color.Red;
        }
    }





    private static DataTable GetEmployeeCode(MySqlConnection con, string Emp_No)
    {
        string code_query = @"SELECT hr.`Code`
                          FROM `hr_employeesalarydetails` hr
                          WHERE hr.`Emp_No` = @Emp_No";

        MySqlParameter[] param = new MySqlParameter[]
        {
        new MySqlParameter("@Emp_No", Emp_No)
        };

        DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, code_query, param);
        return dt;
    }

    protected void btnBulkUpload_Click(object sender, EventArgs e)
    {

        if (!BulkInerstion.HasFile)
        {
            message("Please select an Excel file to upload.", true);
            return;
        }

        MySqlTransaction _transaction = null;

        try
        {
            using (var con = DAL.GetConnection())
            {

                _transaction = con.BeginTransaction();
                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

                using (var package = new ExcelPackage(BulkInerstion.FileContent))
                {
                    if (package.Workbook.Worksheets.Count == 0)
                        throw new Exception("The uploaded Excel file does not contain any worksheets.");

                    ExcelWorksheet worksheet = package.Workbook.Worksheets.First();
                    DataTable dt = new DataTable();
                    // new code 
                    for (int col = 1; col <= worksheet.Dimension.Columns; col++)
                        dt.Columns.Add(worksheet.Cells[1, col].Text.Trim());
                    for (int row = 2; row <= worksheet.Dimension.Rows; row++)
                    {
                        DataRow dataRow = dt.NewRow();
                        bool hasData = false;


                        for (int col = 1; col <= dt.Columns.Count; col++)
                        {
                            string cellValue = worksheet.Cells[row, col].Text.Trim();
                            dataRow[col - 1] = cellValue;


                            if (!string.IsNullOrEmpty(cellValue))
                            {
                                hasData = true;
                            }
                        }


                        if (hasData)
                        {
                            dt.Rows.Add(dataRow);
                        }
                        else
                        {
                            // Optionally, you can log or output that this row was skipped
                            // Example: Console.WriteLine($"Skipping empty row {row}");
                        }
                    }

                    foreach (DataRow row in dt.Rows)
                    {
                        if (string.IsNullOrEmpty(row["EmpCode"].ToString().Trim()))
                        {

                            continue;
                        }

                        string empCode = row["EmpCode"].ToString().Trim();
                        DateTime AppointmentDate = DateTime.Parse(row["AppointmentDate"].ToString());

                        //string dateString = row["AppointmentDate"]?.ToString();
                        //DateTime AppointmentDate;

                        //if (DateTime.TryParse(dateString, out AppointmentDate))
                        //{
                        //    // Successfully parsed
                        //}
                        //else
                        //{
                        //    // Handle invalid date format
                        //    Console.WriteLine("Invalid date string: " + dateString);
                        //}




                        string Paymode = row["PayMode"].ToString().ToUpper();
                        string Basic_Salary = Convert.ToDecimal(row["BasicSalary"]).ToString();
                        decimal HouseRent = Convert.ToDecimal(row["HouseRent"]);
                        decimal Medical = Convert.ToDecimal(row["Medical"]);
                        decimal Utility = Convert.ToDecimal(row["Utility"]);
                        //decimal OtherAllowence = Convert.ToDecimal(row["OtherAllownces"]);
                        decimal SalaryAdjustment = Convert.ToDecimal(row["SalaryAdjustmentFixed"]);
                        decimal TotalFixedGross = Convert.ToDecimal(row["TotalFixedGross"]);
                        decimal NewBasicSalary = Convert.ToDecimal(row["NewBasicSalary"]);
                        decimal FixGrossSalary = Convert.ToDecimal(row["FixGrossSalary"]);

                        decimal OtherExtraFixed = Convert.ToDecimal(row["OtherExtrasFixed"]);

                        string Comments = row["Comment"].ToString().Trim();
                        if (Paymode == "CASH" || Paymode == "C")
                        {
                            Paymode = "C";
                        }
                        else if (Paymode == "BANK" || Paymode == "B")
                        {
                            Paymode = "B";
                        }
                        else
                        {
                            Paymode = "Q";
                        }

                        if (empCode.Length == 13)
                        {
                            empCode = empCode.PadLeft(14, '0');
                        }

                        if (!string.IsNullOrEmpty(empCode))
                        {
                            if (empCode.Length <= 5)
                            {
                                empCode = empCode.PadLeft(14, '0');
                            }
                        }

                        string _salaryDetCode = LCS.BulkUploadGetID("hr_employeesalarydetails", "Code");

                        var chkentry = DAL.ExecuteDataTable(con, CommandType.Text, "select if(exists(select 1 from hr_employeesalarydetails where EMP_NO='" + empCode + "' limit 1),1,0);");

                        //if (chkentry != null)
                        //{
                        if (chkentry.Rows[0][0].ToString() == "1")
                        {
                            string EmployeeCode = "";

                            string query = "SELECT Code FROM hr_employeesalarydetails WHERE EMP_NO = @Emp_No LIMIT 1;";

                            // Prepare parameters
                            List<MySqlParameter> parameters = new List<MySqlParameter>
                                 {
                                    new MySqlParameter("@Emp_No", empCode)
                              };

                            // Execute and fetch result
                            DataTable dta = DAL.ExecuteDataTable(con, CommandType.Text, query, parameters.ToArray());

                            if (dta.Rows.Count > 0)
                            {
                                EmployeeCode = dta.Rows[0]["Code"].ToString();
                            }


                            string Updated_query = @"  

                                  SET @salAmt = " + Convert.ToDecimal(string.IsNullOrEmpty(Basic_Salary) ? Basic_Salary : Basic_Salary) + " - ((SELECT IFNULL(SUM(IFNULL( inc.Amount,0)),0)  FROM hr_increment inc " +
                     " WHERE TRIM(inc.ID)='" + empCode + "' AND fromDate<=NOW() AND inc.Type='I')- (SELECT IFNULL(SUM(IFNULL( inc.Amount,0)),0)  FROM hr_increment inc " +
                    " WHERE TRIM(inc.ID)= '" + empCode + "' AND fromDate<=NOW() AND inc.Type='D')); " +
                    "UPDATE hr_employeesalarydetails SET SalaryAmount=@salAmt, EffectiveFrom=@EffectiveFrom,  IncrementAmount= @salAmt, Current_Flag = @Current_Flag,AmtCash = @AmtCash,Comments = @Comments,   UpdatedBy = @UpdatedBy,Updated_Date = @Updated_Date WHERE Code = @Code ;";



                            if (string.IsNullOrEmpty(txtFixBasicSalary.Text) && Convert.ToDecimal(FixGrossSalary) >= 40000)
                            {
                                decimal hR = Math.Round(Convert.ToDecimal(HouseRent)); /*: Convert.ToDecimal(txtHouseRent.Text);*/
                                decimal med = Math.Round(Convert.ToDecimal(Medical));
                                decimal utility = Math.Round(Convert.ToDecimal(Utility));
                                //decimal ent = !string.IsNullOrEmpty(txtEntertainment.Text) ? Math.Round(Convert.ToDecimal(txtEntertainment.Text)) : Convert.ToDecimal(txtEntertainment.Text);
                                //decimal conv = !string.IsNullOrEmpty(txtConveyance.Text) ? Math.Round(Convert.ToDecimal(txtConveyance.Text)) : Convert.ToDecimal(txtConveyance.Text);
                                //decimal cola = !string.IsNullOrEmpty(txtCOLA.Text) ? Math.Round(Convert.ToDecimal(txtCOLA.Text)) : Convert.ToDecimal(txtCOLA.Text);

                                var allowncesCodes = con.QueryAsync<EmpAllowncesDetail>(@"SELECT * FROM (SELECT 1 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%HOUSE%' OR SHortName = 'HR') AND `Fix_Amount` = @hRent 
UNION
SELECT 2 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%MEDICAL%' OR SHortName = 'MD') AND `Fix_Amount` = @medical 
UNION
SELECT 3 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%UTILITY%' OR SHortName = 'UT') AND `Fix_Amount` = @utility  
UNION
SELECT 4 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%Entertainment%' OR SHortName = 'ENT') AND `Fix_Amount` =  @entr 
UNION
SELECT 5 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%CONVEYANCE%' OR SHortName = 'CA') AND `Fix_Amount` = @conv 
UNION
SELECT 6 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%COLA%') AND `Fix_Amount` = @cola ) AS xb GROUP BY xb.Id", new { @hRent = hR, @medical = med, @utility = utility }, commandTimeout: int.MaxValue).Result;


                                var dictionary = new Dictionary<int, string> { { 1, "House Rent " + hR }, { 2, "Medical " + med }, { 3, "Utility " + utility } };
                                var ShortName = new Dictionary<int, string> { { 1, "HR" }, { 2, "MD" }, { 3, "UT" } /*, { 4, "ENT" }, { 5, "CN" }, { 6, "COLA" } */ };
                                var glCodes = new Dictionary<int, int> { { 1, 164 }, { 2, 167 }, { 3, 164 } /* , { 4, 263 }, { 5, 306 }, { 6, 164 } */ };

                                if (allowncesCodes.ToList().Count == 0)
                                {
                                    string QueryinsertAllownces = string.Empty;
                                    for (int i = 1; i <= 3; i++)
                                    {
                                        string val = dictionary.Single(x => x.Key == i).Value;
                                        string shtName = ShortName.Single(x => x.Key == i).Value;
                                        int glCodeID = glCodes.Single(x => x.Key == i).Value;

                                        QueryinsertAllownces += @"SET @CID = (SELECT RIGHT(CONCAT('000000',MAX(Code)+ 1),6) AS Code FROM `hr_allow_ded_details`);
                          Insert into hr_allow_ded_details Values(@CID,'" + val + "','" + shtName + "','A',0," + Regex.Match(val, @"\d+").Value + ",'M','NIL','Fix Allownced','" + StateHelper.userid + "','" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "','" + StateHelper.userid + "','" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "'," + glCodeID + ");";
                                    }

                                    DAL.ExecuteNonQuery(con, CommandType.Text, QueryinsertAllownces);


                                    var abc = con.QueryAsync<EmpAllowncesDetail>(@"SELECT * FROM (
SELECT 1 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%HOUSE%' OR SHortName = 'HR') AND `Fix_Amount` = @hRent 
UNION
SELECT 2 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%MEDICAL%' OR SHortName = 'MD') AND `Fix_Amount` = @medical 
UNION
SELECT 3 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%UTILITY%' OR SHortName = 'UT') AND `Fix_Amount` = @utility  
UNION
SELECT 4 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%Entertainment%' OR SHortName = 'ENT') AND `Fix_Amount` =  @entr 
UNION
SELECT 5 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%CONVEYANCE%' OR SHortName = 'CA') AND `Fix_Amount` = @conv 
UNION
SELECT 6 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%COLA%') AND `Fix_Amount` = @cola ) AS xb GROUP BY xb.Id", new { @hRent = txtHouseRent.Text, @medical = txtMedical.Text, @utility = txtUtility.Text }, commandTimeout: int.MaxValue).Result;


                                    allowncesCodes = abc;

                                }


                                //DateTime now = DateTime.Now;
                                //int effectiveToMonth = now.Month == 1 ? 12 : now.Month - 1;
                                //int effectiveToYear = now.Month == 1 ? now.Year - 1 : now.Year;
                                //DateTime allowanceFromToDate = new DateTime(effectiveToYear, effectiveToMonth, 16);
                                //DateTime allowanceEffetiveDate = new DateTime(effectiveToYear, effectiveToMonth, 25);
                                //string allowanceFromToStr = allowanceEffetiveDate.ToString("yyyy-MM-dd");
                                //string allowanceEffectiveToStr = allowanceFromToDate.ToString("yyyy-MM-dd");

                                DateTime ToDate = DateTime.Now;
                                DateTime FromDate = AppointmentDate;
                                string allowanceFromToStr = ToDate.ToString("yyyy-MM-dd");
                                string allowanceEffectiveToStr = AppointmentDate.ToString("yyyy-MM-dd");

                                if (allowncesCodes.ToList().Count > 0)
                                {

                                    string _insertQuery = string.Empty;
                                    //_insertQuery = @"UPDATE hr_employeead_details SET `EffectiveTo` = NOW() WHERE Emp_no = '" + txtEmployeeCode.Text.ToString() + "' AND `EffectiveTo` IS NULL  and AD_CODE NOT IN (000061,007234,008083,008143,009177,009178,009421,011934);";
                                    _insertQuery = @"UPDATE hr_employeead_details SET `EffectiveTo` = '" + allowanceFromToStr + "'  WHERE Emp_no = '" + empCode + "' AND `EffectiveTo` IS NULL  and AD_CODE NOT IN (000061, 011934, 008083, 008143, 007234, 009177, 009178, 009421, 013147, 013148, 013149, 013150, 013151);";

                                    for (int i = 1; i <= 3; i++)
                                    {
                                        var allownceObj = allowncesCodes.FirstOrDefault(x => x.ID == i);
                                        if (allownceObj == null)
                                        {
                                            string val = dictionary.Single(x => x.Key == i).Value;
                                            string shtName = ShortName.Single(x => x.Key == i).Value;
                                            int glCodeID = glCodes.Single(x => x.Key == i).Value;

                                            string QueryinsertAllowncesSingle = @"SET @CID = (SELECT RIGHT(CONCAT('000000',MAX(Code)+ 1),6) AS Code FROM `hr_allow_ded_details`);
                              Insert into hr_allow_ded_details Values(@CID,'" + val + "','" + shtName + "','A',0," + Regex.Match(val, @"\d+").Value + ",'M','NIL','Fixed Allownce','" + StateHelper.userid + "','" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "','" + StateHelper.userid + "','" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "'," + glCodeID + ");";


                                            DAL.ExecuteNonQuery(con, CommandType.Text, QueryinsertAllowncesSingle);
                                            // throw new ArgumentException(val+" Allownce not Found.Firstly Open Allownce!");
                                        }
                                        _insertQuery += @"
                                   SET @CID = (SELECT RIGHT(CONCAT('000000',MAX(Code)+ 1),6) AS Code FROM `hr_employeead_details`);
                                      INSERT INTO hr_employeead_details 
                                        VALUES(@CID, '" + empCode + @"', '" + allownceObj.Code + @"', 
                                       '" + allowanceEffectiveToStr + @"', NULL, " + _effectiveFrom.SelectedDate.Value.Year + @", NULL, 
                                        'Salary Breakup', b'1', '" + StateHelper.userid + @"', NOW(), '" + StateHelper.userid + @"', NOW());";
                                    }

                                    DAL.ExecuteNonQuery(con, CommandType.Text, _insertQuery);

                                }

                            }

                            if (string.IsNullOrEmpty(txtFixBasicSalary.Text) && Convert.ToDecimal(FixGrossSalary) < 40000)
                            {
                                decimal hR = Math.Round(Convert.ToDecimal(HouseRent)); /*: Convert.ToDecimal(txtHouseRent.Text);*/
                                decimal med = Math.Round(Convert.ToDecimal(Medical));
                                decimal utility = Math.Round(Convert.ToDecimal(Utility));
                                //decimal ent = !string.IsNullOrEmpty(txtEntertainment.Text) ? Math.Round(Convert.ToDecimal(txtEntertainment.Text)) : Convert.ToDecimal(txtEntertainment.Text);
                                //decimal conv = !string.IsNullOrEmpty(txtConveyance.Text) ? Math.Round(Convert.ToDecimal(txtConveyance.Text)) : Convert.ToDecimal(txtConveyance.Text);
                                //decimal cola = !string.IsNullOrEmpty(txtCOLA.Text) ? Math.Round(Convert.ToDecimal(txtCOLA.Text)) : Convert.ToDecimal(txtCOLA.Text);

                                var allowncesCodes = con.QueryAsync<EmpAllowncesDetail>(@"SELECT * FROM (SELECT 1 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%HOUSE%' OR SHortName = 'HR') AND `Fix_Amount` = @hRent 
UNION
SELECT 2 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%MEDICAL%' OR SHortName = 'MD') AND `Fix_Amount` = @medical 
UNION
SELECT 3 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%UTILITY%' OR SHortName = 'UT') AND `Fix_Amount` = @utility  
UNION
SELECT 4 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%Entertainment%' OR SHortName = 'ENT') AND `Fix_Amount` =  @entr 
UNION
SELECT 5 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%CONVEYANCE%' OR SHortName = 'CA') AND `Fix_Amount` = @conv 
UNION
SELECT 6 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%COLA%') AND `Fix_Amount` = @cola ) AS xb GROUP BY xb.Id", new { @hRent = hR, @medical = med, @utility = utility }, commandTimeout: int.MaxValue).Result;


                                var dictionary = new Dictionary<int, string> { { 1, "House Rent " + hR }, { 2, "Medical " + med }, { 3, "Utility " + utility } };
                                var ShortName = new Dictionary<int, string> { { 1, "HR" }, { 2, "MD" }, { 3, "UT" } /*, { 4, "ENT" }, { 5, "CN" }, { 6, "COLA" } */ };
                                var glCodes = new Dictionary<int, int> { { 1, 164 }, { 2, 167 }, { 3, 164 } /* , { 4, 263 }, { 5, 306 }, { 6, 164 } */ };

                                if (allowncesCodes.ToList().Count == 0)
                                {
                                    string QueryinsertAllownces = string.Empty;
                                    for (int i = 1; i <= 3; i++)
                                    {
                                        string val = dictionary.Single(x => x.Key == i).Value;
                                        string shtName = ShortName.Single(x => x.Key == i).Value;
                                        int glCodeID = glCodes.Single(x => x.Key == i).Value;

                                        QueryinsertAllownces += @"SET @CID = (SELECT RIGHT(CONCAT('000000',MAX(Code)+ 1),6) AS Code FROM `hr_allow_ded_details`);
                          Insert into hr_allow_ded_details Values(@CID,'" + val + "','" + shtName + "','A',0," + Regex.Match(val, @"\d+").Value + ",'M','NIL','Fix Allownced','" + StateHelper.userid + "','" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "','" + StateHelper.userid + "','" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "'," + glCodeID + ");";
                                    }

                                    DAL.ExecuteNonQuery(con, CommandType.Text, QueryinsertAllownces);


                                    var abc = con.QueryAsync<EmpAllowncesDetail>(@"SELECT * FROM (
SELECT 1 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%HOUSE%' OR SHortName = 'HR') AND `Fix_Amount` = @hRent 
UNION
SELECT 2 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%MEDICAL%' OR SHortName = 'MD') AND `Fix_Amount` = @medical 
UNION
SELECT 3 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%UTILITY%' OR SHortName = 'UT') AND `Fix_Amount` = @utility  
UNION
SELECT 4 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%Entertainment%' OR SHortName = 'ENT') AND `Fix_Amount` =  @entr 
UNION
SELECT 5 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%CONVEYANCE%' OR SHortName = 'CA') AND `Fix_Amount` = @conv 
UNION
SELECT 6 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%COLA%') AND `Fix_Amount` = @cola ) AS xb GROUP BY xb.Id", new { @hRent = txtHouseRent.Text, @medical = txtMedical.Text, @utility = txtUtility.Text }, commandTimeout: int.MaxValue).Result;


                                    allowncesCodes = abc;

                                }

                                //DateTime now = DateTime.Now;
                                //int effectiveToMonth = now.Month == 1 ? 12 : now.Month - 1;
                                //int effectiveToYear = now.Month == 1 ? now.Year - 1 : now.Year;
                                //DateTime allowanceFromToDate = new DateTime(effectiveToYear, effectiveToMonth, 16);
                                //DateTime allowanceEffetiveDate = new DateTime(effectiveToYear, effectiveToMonth, 25);
                                //string allowanceFromToStr = allowanceEffetiveDate.ToString("yyyy-MM-dd");
                                //string allowanceEffectiveToStr = allowanceFromToDate.ToString("yyyy-MM-dd");

                                DateTime ToDate = DateTime.Now;
                                DateTime FromDate = AppointmentDate;
                                string allowanceFromToStr = ToDate.ToString("yyyy-MM-dd");
                                string allowanceEffectiveToStr = AppointmentDate.ToString("yyyy-MM-dd");


                                if (allowncesCodes.ToList().Count > 0)
                                {
                                    // New Allowence list which is not closed 000061, 011934, 008083, 008143, 007234, 009177, 009178, 009421, 013147, 013148, 013149, 013150, 013151
                                    // and old Allowence which is implement before New Allowence list in the query 000061,007234,008083,008143,009177,009178,009421,011934
                                    string _insertQuery = string.Empty;
                                    _insertQuery = @"UPDATE hr_employeead_details SET `EffectiveTo` = '" + allowanceFromToStr + "'  WHERE Emp_no = '" + empCode + "' AND `EffectiveTo` IS NULL  and AD_CODE NOT IN (000061, 011934, 008083, 008143, 007234, 009177, 009178, 009421, 013147, 013148, 013149, 013150, 013151);";

                                    //                                        for (int i = 1; i <= 3; i++)
                                    //                                        {
                                    //                                            var allownceObj = allowncesCodes.FirstOrDefault(x => x.ID == i);
                                    //                                            if (allownceObj == null)
                                    //                                            {
                                    //                                                string val = dictionary.Single(x => x.Key == i).Value;
                                    //                                                string shtName = ShortName.Single(x => x.Key == i).Value;
                                    //                                                int glCodeID = glCodes.Single(x => x.Key == i).Value;

                                    //                                                string QueryinsertAllowncesSingle = @"SET @CID = (SELECT RIGHT(CONCAT('000000',MAX(Code)+ 1),6) AS Code FROM `hr_allow_ded_details`);
                                    //                              Insert into hr_allow_ded_details Values(@CID,'" + val + "','" + shtName + "','A',0," + Regex.Match(val, @"\d+").Value + ",'M','NIL','Fixed Allownce','" + StateHelper.userid + "','" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "','" + StateHelper.userid + "','" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "'," + glCodeID + ");";


                                    //                                                DAL.ExecuteNonQuery(con, CommandType.Text, QueryinsertAllowncesSingle);
                                    //                                                // throw new ArgumentException(val+" Allownce not Found.Firstly Open Allownce!");
                                    //                                            }
                                    //                                            //            _insertQuery += @"
                                    //                                            //SET @CID = (SELECT RIGHT(CONCAT('000000',MAX(Code)+ 1),6) AS Code FROM `hr_employeead_details`);
                                    //                                            //INSERT INTO hr_employeead_details VALUES (@CID,'" + txtEmployeeCode.Text + "','" + allownceObj.Code + "',Now(),NULL," + _effectiveFrom.SelectedDate.Value.Year + ",NULL,'Salary Breakup',b'1','" + StateHelper.userid + "',Now(),'" + StateHelper.userid + "',Now());";

                                    //                                            //        }

                                    //                                            _insertQuery += @"
                                    //SET @CID = (SELECT RIGHT(CONCAT('000000',MAX(Code)+ 1),6) AS Code FROM `hr_employeead_details`);
                                    //INSERT INTO hr_employeead_details 
                                    //VALUES(@CID, '" + empCode + @"', '" + allownceObj.Code + @"', 
                                    //'" + allowanceEffectiveToStr + @"', NULL, " + _effectiveFrom.SelectedDate.Value.Year + @", NULL, 
                                    //'Salary Breakup', b'1', '" + StateHelper.userid + @"', NOW(), '" + StateHelper.userid + @"', NOW());";
                                    //                                        }


                                    for (int i = 1; i <= 3; i++)
                                    {
                                        var allownceObj = allowncesCodes.FirstOrDefault(x => x.ID == i);
                                        if (allownceObj == null)
                                        {
                                            string val = dictionary.Single(x => x.Key == i).Value;
                                            string shtName = ShortName.Single(x => x.Key == i).Value;
                                            int glCodeID = glCodes.Single(x => x.Key == i).Value;

                                            string QueryinsertAllowncesSingle = @"SET @CID = (SELECT RIGHT(CONCAT('000000',MAX(Code)+ 1),6) AS Code FROM `hr_allow_ded_details`);
Insert into hr_allow_ded_details 
Values(@CID,'" + val + "','" + shtName + "','A',0," + Regex.Match(val, @"\d+").Value + ",'M','NIL','Fixed Allownce','" + StateHelper.userid + "','" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "','" + StateHelper.userid + "','" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "'," + glCodeID + ");";

                                            DAL.ExecuteNonQuery(con, CommandType.Text, QueryinsertAllowncesSingle);

                                            // Now manually create the allowance object to avoid null
                                            allownceObj = new EmpAllowncesDetail
                                            {
                                                ID = i,
                                                Code = val,
                                                Fix_Amount = Convert.ToInt32(Regex.Match(val, @"\d+").Value)
                                            };
                                        }

                                        _insertQuery += @"
SET @CID = (SELECT RIGHT(CONCAT('000000',MAX(Code)+ 1),6) AS Code FROM `hr_employeead_details`);
INSERT INTO hr_employeead_details 
VALUES(@CID, '" + empCode + @"', '" + allownceObj.Code + @"', 
'" + allowanceEffectiveToStr + @"', NULL, " + _effectiveFrom.SelectedDate.Value.Year + @", NULL, 
'Salary Breakup', b'1', '" + StateHelper.userid + @"', NOW(), '" + StateHelper.userid + @"', NOW());";
                                    }



                                    DAL.ExecuteNonQuery(con, CommandType.Text, _insertQuery);

                                }

                            }

                            //  DataRow lastEffectiveFromDate = ValidatePageUpdate();

                            List<MySqlParameter> paramaters = new List<MySqlParameter>
                        {
                                            new MySqlParameter("@Code",EmployeeCode),
                                            new MySqlParameter("@Emp_No",empCode),
                                            new MySqlParameter("@SalaryAmount",Basic_Salary),
                                            new MySqlParameter("@EffectiveFrom",AppointmentDate),
                                            new MySqlParameter("@IncrementAmount",string.IsNullOrEmpty(Basic_Salary)?DBNull.Value:(object)Basic_Salary),
                                            new MySqlParameter("@Current_Flag",Paymode),
                                            new MySqlParameter("@AmtCash","0"),
                                            new MySqlParameter("@Comments",Comments),
                                            new MySqlParameter("@CreatedBy",StateHelper.userid),
                                            new MySqlParameter("@Created_Date",DateTime.Now),
                                            new MySqlParameter("@UpdatedBy",StateHelper.userid),
                                            new MySqlParameter("@Updated_Date",DateTime.Now)
                        };

                            //ModeUpdate.Value = "1";
                            //if (lastEffectiveFromDate != null && ModeUpdate.Value == "0")
                            //{
                            //    _sqlQuery += "Update hr_employeesalarydetails Set EffectiveTo=@EffectiveFromCurrent where Code=@lastestCode;";
                            //    paramaters.Add(new MySqlParameter("@lastestCode", lastEffectiveFromDate.Field<string>("Code")));
                            //    paramaters.Add(new MySqlParameter("@EffectiveFromCurrent", _effectiveFrom.SelectedDate.Value.AddDays(-1)));
                            //}

                            //_transaction = con.BeginTransaction();

                            /* Recording Changes before update */

                            var _params = new MySqlParameter[] {
                    new MySqlParameter("@Code",EmployeeCode),
                    new MySqlParameter("@Emp_No",empCode)
                };

                            LCS.AuditChanges(con, "hr_employeesalarydetails", "U", _params);
                            int noOfRowsUpdated = DAL.ExecuteNonQuery(con, CommandType.Text, Updated_query, paramaters.ToArray());

                            if (noOfRowsUpdated == -1)
                            {
                                throw new ArgumentException("Error while updating data in the database");
                            }
                            //_transaction.Commit();
                            //getdata();
                            //buttonscheck();
                            //message("Record updated Successfully", false);
                        }


                        //}

                        else
                        {


                            string insertquery = @"Insert INTO hr_employeesalarydetails 
                        VALUES
                          (
                            @Code,
                            @Emp_No,
                            @SalaryAmount,
                            @EffectiveFrom,
                            @EffectiveTo,
                            @SalaryYear,
                            @IncrementAmount,
                            @Current_Flag,
                            @AmtCash,
                            @Comments,
                            @CreatedBy,
                            @Created_Date,
                            @UpdatedBy,
                            @Updated_Date
                          );";



                            var allowncesCodes = con.QueryAsync<EmpAllowncesDetail>(@"SELECT * FROM (SELECT 1 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%HOUSE%' OR SHortName = 'HR') AND `Fix_Amount` = @hRent 
UNION
SELECT 2 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%MEDICAL%' OR SHortName = 'MD') AND `Fix_Amount` = @medical 
UNION
SELECT 3 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%UTILITY%' OR SHortName = 'UT') AND `Fix_Amount` = @utility  
UNION
SELECT 4 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%Entertainment%' OR SHortName = 'ENT') AND `Fix_Amount` =  @entr 
UNION
SELECT 5 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%CONVEYANCE%' OR SHortName = 'CA') AND `Fix_Amount` = @conv 
UNION
SELECT 6 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%COLA%') AND `Fix_Amount` = @cola ) AS xb GROUP BY xb.Id", new { @hRent = HouseRent, @medical = Medical, @utility = Utility }, commandTimeout: int.MaxValue).Result;

                            var dictionary = new Dictionary<int, string> { { 1, "House Rent " + HouseRent }, { 2, "Medical " + Medical }, { 3, "Utility " + Utility } };
                            var ShortName = new Dictionary<int, string> { { 1, "HR" }, { 2, "MD" }, { 3, "UT" } /* , { 4, "ENT"}, { 5, "CN"}, { 6, "COLA"} */ };
                            var glCodes = new Dictionary<int, int> { { 1, 164 }, { 2, 167 }, { 3, 164 } /* , { 4, 263 }, { 5, 306 }, { 6, 164 } */};

                            if (allowncesCodes.ToList().Count == 0)
                            {
                                string QueryinsertAllownces = string.Empty;
                                for (int i = 1; i <= 3; i++)
                                {
                                    string val = dictionary.Single(x => x.Key == i).Value;
                                    string shtName = ShortName.Single(x => x.Key == i).Value;
                                    int glCodeID = glCodes.Single(x => x.Key == i).Value;

                                    QueryinsertAllownces += @"SET @CID = (SELECT RIGHT(CONCAT('000000',MAX(Code)+ 1),6) AS Code FROM `hr_allow_ded_details`);
                          Insert into hr_allow_ded_details Values(@CID,'" + val + "','" + shtName + "','A',0," + Regex.Match(val, @"\d+").Value + ",'M','NIL','Auto Allownce Open','" + StateHelper.userid + "','" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "','" + StateHelper.userid + "','" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "'," + glCodeID + ");";
                                }

                                DAL.ExecuteNonQuery(con, CommandType.Text, QueryinsertAllownces);

                                allowncesCodes = con.QueryAsync<EmpAllowncesDetail>(@"SELECT * FROM (SELECT 1 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%HOUSE%' OR SHortName = 'HR') AND `Fix_Amount` = @hRent 
UNION
SELECT 2 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%MEDICAL%' OR SHortName = 'MD') AND `Fix_Amount` = @medical 
UNION
SELECT 3 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%UTILITY%' OR SHortName = 'UT') AND `Fix_Amount` = @utility  
UNION
SELECT 4 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%Entertainment%' OR SHortName = 'ENT') AND `Fix_Amount` =  @entr 
UNION
SELECT 5 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%CONVEYANCE%' OR SHortName = 'CA') AND `Fix_Amount` = @conv 
UNION
SELECT 6 AS ID,`Code`,Fix_Amount FROM `hr_allow_ded_details` WHERE `TYPE` = 'A' AND ( FUllName LIKE '%COLA%') AND `Fix_Amount` = @cola ) AS xb GROUP BY xb.Id", new { @hRent = txtHouseRent.Text, @medical = txtMedical.Text, @utility = txtUtility.Text }, commandTimeout: int.MaxValue).Result;

                            }

                            string selectQuery = @"
                              SELECT Code 
                              FROM hr_employeead_details 
                              WHERE Emp_No = @Emp_No 
                                AND EffectiveTo IS NULL 
                              ORDER BY Code DESC 
                              LIMIT 3";

                            var Fetchinglatest3Record = con.Query<string>(selectQuery, new { Emp_No = empCode }).ToList();

                            // Step 2: Update EffectiveTo for each record using Dal.SExecuteNonQuery
                            if (Fetchinglatest3Record.Any())
                            {
                                string updatedQuery = @"
        UPDATE hr_employeead_details 
        SET EffectiveTo = @EffectiveTo 
        WHERE Code = @Code";

                                foreach (var code in Fetchinglatest3Record)
                                {
                                    List<MySqlParameter> param = new List<MySqlParameter>()
        {
            new MySqlParameter("@EffectiveTo", DateTime.Now),
            new MySqlParameter("@Code", code),
        };

                                    int res = DAL.ExecuteNonQuery(con, CommandType.Text, updatedQuery, param.ToArray());
                                }

                            }




                            if (allowncesCodes.ToList().Count > 0)
                            {

                                for (int i = 1; i <= 3; i++)
                                {
                                    var allownceObj = allowncesCodes.FirstOrDefault(x => x.ID == i);
                                    if (allownceObj == null)
                                    {
                                        string val = dictionary.Single(x => x.Key == i).Value;
                                        string shtName = ShortName.Single(x => x.Key == i).Value;
                                        int glCodeID = glCodes.Single(x => x.Key == i).Value;

                                        string QueryinsertAllowncesSingle = @"SET @CID = (SELECT RIGHT(CONCAT('000000',MAX(Code)+ 1),6) AS Code FROM `hr_allow_ded_details`);
                          Insert into hr_allow_ded_details Values(@CID,'" + val + "','" + shtName + "','A',0," + Regex.Match(val, @"\d+").Value + ",'M','NIL','Auto Allownce Open','" + StateHelper.userid + "','" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "','" + StateHelper.userid + "','" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "'," + glCodeID + ");";
                                        DAL.ExecuteNonQuery(con, CommandType.Text, QueryinsertAllowncesSingle);
                                        // throw new ArgumentException(val+" Allownce not Found.Firstly Open Allownce!");
                                    }
                                    else
                                    {


                                        insertquery += @"
                            SET @CID = (SELECT RIGHT(CONCAT('000000',MAX(Code)+ 1),6) AS Code FROM `hr_employeead_details`);
                            INSERT INTO hr_employeead_details VALUES (@CID,@Emp_No,'" + allownceObj.Code + "',@EffectiveFrom,@EffectiveTo,@SalaryYear,@Current_Flag,'Salary Breakup',b'1'," +
                                            "@CreatedBy,@Created_Date,@UpdatedBy,@Updated_Date);";

                                    }

                                }

                            }
                            else
                            {
                                throw new ArgumentException("Allownce not Found.Firstly Open Allownce!");
                            }



                            string BSalary = string.IsNullOrEmpty(Basic_Salary.Trim()) ? Basic_Salary.Trim() : Basic_Salary.Trim();

                            List<MySqlParameter> paramaters = new List<MySqlParameter>()
                                        {
                                           new MySqlParameter("@Code",_salaryDetCode),
                                            new MySqlParameter("@Emp_No",empCode),
                                            new MySqlParameter("@SalaryAmount", BSalary),
                                            new MySqlParameter("@EffectiveFrom",AppointmentDate),
                                            new MySqlParameter("@EffectiveTo", DBNull.Value),
                                            new MySqlParameter("@SalaryYear",AppointmentDate.Year),
                                            new MySqlParameter("@IncrementAmount" ,string.IsNullOrEmpty(Basic_Salary)?Basic_Salary:Basic_Salary),
                                            new MySqlParameter("@Current_Flag",Paymode),
                                            new MySqlParameter("@Comments",Comments),
                                            new MySqlParameter("@AmtCash","0"),
                                             new MySqlParameter("@CreatedBy",StateHelper.userid),
                                             new MySqlParameter("@Created_Date",DateTime.Now),
                                             new MySqlParameter("@UpdatedBy",StateHelper.userid),
                                             new MySqlParameter("@Updated_Date",DateTime.Now)

                                        };
                            try
                            {
                                int insertResult = DAL.ExecuteNonQuery(con, CommandType.Text, insertquery, paramaters.ToArray());
                                if (insertResult <= 0)
                                    throw new Exception($"Insert failed for EmpCode: {empCode}");
                            }
                            catch (MySqlException ex)
                            {
                                ErrorLogger.LogError(ex);
                                message("Database Error", true);
                            }


                        }

                        try
                        {

                            string updatequery = "";
                            updatequery = @"
    UPDATE hr_employeepersonaldetail
    SET 
        OtherExtraFixed = @OtherExtraFixed,
        SalaryAdjustmentExtraFixed = @SalaryAdjustmentExtraFixed,
        TotalFixedGross = @TotalFixedGross,
        NewBasicSalary = @NewBasicSalary,
        FixGrossSalary = @FixGrossSalary,
        BasicSalary = @BasicSalary,
        CreatedBy = @CreatedBy,
        Created_Date = @Created_Date,
        UpdatedBy = @UpdatedBy,
        Updated_Date = @Updated_Date
    WHERE Emp_No = @Emp_No;
";
                            List<MySqlParameter> updateparamaters = new List<MySqlParameter>() {
                             new MySqlParameter("@Emp_No",empCode),
                             new MySqlParameter("@OtherExtraFixed",OtherExtraFixed),
                             new MySqlParameter("@SalaryAdjustmentExtraFixed",SalaryAdjustment),
                             new MySqlParameter("@TotalFixedGross",TotalFixedGross),
                             new MySqlParameter("@NewBasicSalary",NewBasicSalary),
                             new MySqlParameter("@FixGrossSalary",FixGrossSalary),
                             new MySqlParameter("@BasicSalary",Basic_Salary),
                             new MySqlParameter("@CreatedBy",StateHelper.userid),
                             new MySqlParameter("@Created_Date",DateTime.Now),
                             new MySqlParameter("@UpdatedBy",StateHelper.userid),
                             new MySqlParameter("@Updated_Date",DateTime.Now)
                            };

                            int finalinsertResult = DAL.ExecuteNonQuery(con, CommandType.Text, updatequery, updateparamaters.ToArray());
                            if (finalinsertResult <= 0)
                                throw new Exception($"Insert failed for EmpCode: {empCode}");
                        }
                        catch (MySqlException ex)
                        {
                            ErrorLogger.LogError(ex);
                            message("Database Error", true);
                        }

                    }



                    _transaction.Commit();
                    Session["UploadSuccessMessage"] = "Bulk upload completed successfully.";
                    Response.Redirect(Request.RawUrl);
                    //message("Bulk upload completed successfully.", false);

                }
            }

        }
        catch (Exception ex)
        {
            if (_transaction != null && _transaction.Connection?.State == ConnectionState.Open)
                _transaction.Rollback();

            ErrorLogger.LogError(ex);
            message("Bulk upload failed: " + ex.Message, true);
        }
    }


    public class EmpAllowncesDetail
    {
        public int ID { get; set; }
        public string Code { get; set; }
        public int Fix_Amount { get; set; }

    }


}
