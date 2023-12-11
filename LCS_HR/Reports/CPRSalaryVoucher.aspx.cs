using AjaxControlToolkit;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Reports_CPRSalaryVoucher : System.Web.UI.Page
{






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
    private void BindParentDept()
    {
        using (var con = DAL.GetConnection())
        {

            var ParentDeptList = DAL.ExecuteDataTable(con, CommandType.Text, " SELECT PDID, PDName FROM hr_parentdepartment ");

            DataRow row = ParentDeptList.NewRow();

            row[1] = "Select All";
            row[0] = "0";
            ParentDeptList.Rows.InsertAt(row, 0);

            ddlPdept.DataTextField = "PDName";
            ddlPdept.DataValueField = "PDID";
            ddlPdept.DataSource = ParentDeptList;
            ddlPdept.DataBind();

        }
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
      
        rowPdept.Visible = true;
      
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
      
        //   rfvdept.Enabled = false;
  
        rowdept.Visible = false;
        btnUpload.Enabled = StateHelper.user_role == "021" ? false : true;
        txtempdesc.Enabled = StateHelper.user_role == "021" ? false : true;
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

    protected void ddlPdept_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindSubDept();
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
    private void CleanUp()
    {
        txtempdesc.Clear();
        txtempcode.Clear();
        txtempdesc.Focus();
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

    protected void btnUpload_Click(object sender, EventArgs e)
    {
        try
        {
            int result = 0;
            string criteria = "''";
            StringBuilder sqlQuery = new StringBuilder();
            sqlQuery.Append($@"
            SELECT 
            s.Emp_No AS EmpNo,
            p.NAME AS NAME,
            CONCAT(pd.PDName,' - ( ',sd.FullName,' )') AS Department,
            s.amount_cash AS AmountCash,
            CONCAT(MONTHNAME(STR_TO_DATE(s.SalaryMonth,'%m')),'-',s.SalaryYear) SalaryMonth,
            s.SalaryYear
             FROM lcs_hr.hr_salaryprocessed_hdr s
            INNER JOIN lcs_hr.hr_employeepersonaldetail p ON p.EMP_NO= s.Emp_No AND p.LEFT_DATE IS NULL
            INNER JOIN lcs_hr.hr_employeedepartmentdetails d ON d.Emp_No = p.EMP_NO AND d.ToDate IS NULL
            INNER JOIN lcs_hr.hr_subdepartment sd ON sd.SDID=d.DeptCode 
            INNER JOIN lcs_hr.hr_parentdepartment pd ON pd.PDID=sd.ParentID
            WHERE 1=1 AND s.amount_cash <> 0 AND p.IsExecutive=1
            AND s.SalaryMonth=@month AND s.SalaryYear=@year");

            if (dept.Checked)
            {

                if (ddlCity.SelectedValue != "00" && ddlCity.SelectedValue != "0" && !string.IsNullOrEmpty(ddlCity.SelectedValue))
                {
                    sqlQuery.Append(" AND p.`P_CITY_CODE`=@cityID ");
                }
                if (ddlPdept.SelectedValue != "0" && ddlPdept.SelectedValue != "0" && !string.IsNullOrEmpty(ddlPdept.SelectedValue))
                {
                    sqlQuery.Append(" AND sd.`ParentID`=@PDID ");
                }
                if (ddlDepartments.SelectedValue != "0" && ddlDepartments.SelectedValue != "00" && !string.IsNullOrEmpty(ddlDepartments.SelectedValue))
                {
                    sqlQuery.Append(" AND sd.SDID=@dept");
                }


            }
            else
            {

                sqlQuery.Append(" and s.Emp_No=@Emp_No");

            }
            sqlQuery.Append(@" ORDER BY s.Emp_No asc;");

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

            DataTable _fetchedData = DAL.ExecuteDataTable(DAL.GetConnection(), CommandType.Text, sqlQuery.ToString(), _parameters.ToArray());
            if (_fetchedData.Rows.Count > 0)
            {
                if (ddlExport.SelectedValue == "0")
                {
                    ReportsClass rpt = new ReportsClass(
                        _fetchedData,
                        @"Rpts\TestVoucher.rpt",
                        "Salary Expense Voucher",
                        "Leopards Courier Service Pvt. Ltd",
                        (Export)ddlExport.SelectedIndex,
                        Response
                        );

                    rpt.PrintReport();
                }
            }
            else
            {
                throw new ArgumentException("No record found");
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
}